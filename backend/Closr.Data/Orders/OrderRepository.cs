using Microsoft.EntityFrameworkCore;

namespace Closr.Data.Orders;

public class OrderRepository(ClosrDbContext db) : IOrderRepository
{
    public bool TryCreate(Order order, out Product? missing)
    {
        using var transaction = db.Database.BeginTransaction();

        // Always in the same order, so two orders with the same products never wait for each other.
        foreach (var item in order.Items.OrderBy(i => i.ProductId))
        {
            // The check and the change are one UPDATE, so two agents cannot both take the last copy.
            var changed = db.Products
                .Where(p => p.Id == item.ProductId && p.Stock >= item.Quantity)
                .ExecuteUpdate(set => set.SetProperty(p => p.Stock, p => p.Stock - item.Quantity));

            if (changed == 0)
            {
                transaction.Rollback();
                missing = db.Products.AsNoTracking().FirstOrDefault(p => p.Id == item.ProductId);
                return false;
            }
        }

        db.Orders.Add(order);
        db.SaveChanges();
        transaction.Commit();

        missing = null;
        return true;
    }

    public Order? Get(Guid id) => OrdersWithItems().FirstOrDefault(o => o.Id == id);

    public IReadOnlyList<Order> List(OrderState? state) =>
        NewestFirst(OrdersWithItems().Where(o => state == null || o.Status == state));

    public IReadOnlyList<Order> ListByCustomer(Guid customerId) =>
        NewestFirst(OrdersWithItems().Where(o => o.CustomerId == customerId));

    public bool HandToCourier(Guid id) => Move(id, OrderState.Confirmed, OrderState.WithCourier);

    public bool MarkDelivered(Guid id) => Move(id, OrderState.WithCourier, OrderState.Delivered);

    public bool MarkRefusedAndReturnStock(Guid id)
    {
        using var transaction = db.Database.BeginTransaction();

        if (!Move(id, OrderState.WithCourier, OrderState.Refused))
        {
            return false;
        }

        var items = db.OrderItems.AsNoTracking()
            .Where(i => i.OrderId == id).OrderBy(i => i.ProductId).ToList();

        foreach (var item in items)
        {
            db.Products
                .Where(p => p.Id == item.ProductId)
                .ExecuteUpdate(set => set.SetProperty(p => p.Stock, p => p.Stock + item.Quantity));
        }

        transaction.Commit();
        return true;
    }

    // Changes the state only if the order is still in the state "from".
    private bool Move(Guid id, OrderState from, OrderState to) =>
        db.Orders
            .Where(o => o.Id == id && o.Status == from)
            .ExecuteUpdate(set => set.SetProperty(o => o.Status, to)) == 1;

    private IQueryable<Order> OrdersWithItems() =>
        db.Orders.AsNoTracking().Include(o => o.Items).ThenInclude(i => i.Product);

    private static List<Order> NewestFirst(IQueryable<Order> orders) =>
        orders.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Number).ToList();
}
