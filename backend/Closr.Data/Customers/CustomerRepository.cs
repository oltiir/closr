using Microsoft.EntityFrameworkCore;

namespace Closr.Data.Customers;

public class CustomerRepository(ClosrDbContext db) : ICustomerRepository
{
    public Customer? FindByHandle(string channel, string handle)
    {
        var wanted = handle.ToLower();

        return WithDetails().FirstOrDefault(c =>
            c.Identities.Any(i => i.Channel == channel && i.Handle.ToLower() == wanted));
    }

    public Customer? Get(Guid id) => WithDetails().FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Customer> FindByPhoneOrEmail(string? phone, string? email)
    {
        var wantedEmail = email?.ToLower();

        return WithDetails()
            .Where(c => c.MergedIntoId == null)
            .Where(c => (phone != null && c.Phone == phone)
                || (wantedEmail != null && c.Email != null && c.Email.ToLower() == wantedEmail))
            .ToList();
    }

    public IReadOnlyList<Customer> List(string? search)
    {
        // Merged customers are not shown, only the one we kept.
        var query = WithDetails().Where(c => c.MergedIntoId == null);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();

            query = query.Where(c => c.Name.ToLower().Contains(text)
                || (c.Phone != null && c.Phone.Contains(text))
                || (c.Email != null && c.Email.ToLower().Contains(text)));
        }

        return query.OrderBy(c => c.Name).ToList();
    }

    public void Add(Customer customer) => db.Customers.Add(customer);

    public void Save() => db.SaveChanges();

    private IQueryable<Customer> WithDetails() =>
        db.Customers
            .Include(c => c.Identities)
            .Include(c => c.RiskFlags);
}