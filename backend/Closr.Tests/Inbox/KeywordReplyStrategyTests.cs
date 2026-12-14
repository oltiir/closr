using Closr.Business.Inbox.Assistant;
using Closr.Business.Orders;
using Closr.Tests.Fakes;

namespace Closr.Tests.Inbox;

public class KeywordReplyStrategyTests
{
    [Fact]
    public void Suggest_WhereIsMyOrder_AnswersWithTheStatus()
    {
        var blerim = Guid.NewGuid();
        var orders = new FakeOrderService();
        orders.Orders.Add(new OrderInfo(
            Guid.NewGuid(), 1044, blerim, "", "", OrderStatus.WithCourier, 7.50m, DateTime.UtcNow, []));

        var reply = new KeywordReplyStrategy(orders).Suggest("Ku është porosia ime?", blerim);

        Assert.Equal("Porosia #1044 është te korrieri.", reply.Text);
    }
}
