using System.Globalization;
using System.Text.RegularExpressions;
using Closr.Business.Orders;

namespace Closr.Business.Inbox.Assistant;

public class KeywordReplyStrategy(IOrderService orders) : IReplyStrategy
{
    private static readonly string[] OrderWords = ["porosia", "porosinë", "porosine", "my order"];

    private static readonly string[] ProductWords =
        ["sa kushton", "çmim", "cmim", "price", "how much", "keni", "stok", "in stock", "do you have"];

    public AssistantReply Suggest(string text, Guid customerId)
    {
        if (OrderWords.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase)))
            return new AssistantReply(AnswerAboutOrder(customerId));

        if (ProductWords.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase)))
            return new AssistantReply(AnswerAboutProduct(text));

        return new AssistantReply(null);
    }

    private string? AnswerAboutOrder(Guid customerId)
    {
        var order = orders.FindOrdersByCustomer(customerId).FirstOrDefault();
        if (order is null) return null;

        var status = order.Status switch
        {
            OrderStatus.Confirmed => "e konfirmuar",
            OrderStatus.WithCourier => "te korrieri",
            OrderStatus.Delivered => "e dorëzuar",
            _ => "e refuzuar"
        };

        return $"Porosia #{order.Number} është {status}.";
    }

    private string? AnswerAboutProduct(string text)
    {
        var series = orders.ListSeries()
            .FirstOrDefault(name => text.Contains(name, StringComparison.OrdinalIgnoreCase));

        // Numri i pare ne mesazh eshte vellimi
        int.TryParse(Regex.Match(text, @"\d+").Value, out var volume);

        if (series is null || volume == 0) return null;

        var product = orders.GetProductInfo(series, volume);
        if (product is null) return null;

        if (product.Stock == 0) return $"{series} vol. {volume} nuk e kemi në stok tani.";

        var price = product.Price.ToString("0.00", CultureInfo.InvariantCulture);
        return $"Po, e kemi. {series} vol. {volume} kushton {price} € dhe kemi {product.Stock} copë në stok.";
    }
}
