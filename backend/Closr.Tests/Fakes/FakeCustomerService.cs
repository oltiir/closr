using Closr.Business.Customers;
using Closr.Business.Inbox.Channels;

namespace Closr.Tests.Fakes;


public class FakeCustomerService : ICustomerService
{
    private readonly Dictionary<(Channel, string), CustomerInfo> customers = new();

    
    public HashSet<Guid> RiskyIds { get; } = new();


    public List<(Guid CustomerId, int OrderNumber, DeliveryOutcome Outcome)> RecordedOutcomes { get; } = new();

    public CustomerInfo ResolveCustomer(Channel channel, string handle)
    {
        if (string.IsNullOrWhiteSpace(handle))
            throw new ArgumentException("The handle is empty.", nameof(handle));

        var key = (channel, handle.Trim().ToLowerInvariant());

        if (!customers.TryGetValue(key, out var customer))
        {
            customer = new CustomerInfo(Guid.NewGuid(), handle.Trim(), null, null, false);
            customers[key] = customer;
        }

        return customer with { IsRisky = RiskyIds.Contains(customer.Id) };
    }

    public bool IsRisky(Guid customerId) => RiskyIds.Contains(customerId);

    public void RecordOrderOutcome(Guid customerId, int orderNumber, DeliveryOutcome outcome)
    {
        if (!customers.Values.Any(c => c.Id == customerId))
            throw new KeyNotFoundException($"Unknown customer: {customerId}");

        RecordedOutcomes.Add((customerId, orderNumber, outcome));

        if (outcome == DeliveryOutcome.Refused)
            RiskyIds.Add(customerId);
    }

    public CustomerDetail? GetCustomer(Guid customerId)
    {
        var customer = customers.Values.FirstOrDefault(c => c.Id == customerId);

        return customer is null
            ? null
            : new CustomerDetail(customer with { IsRisky = IsRisky(customerId) }, [], []);
    }

    public IReadOnlyList<CustomerInfo> ListCustomers(string? search) => customers.Values
        .Where(c => string.IsNullOrWhiteSpace(search) || c.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
        .Select(c => c with { IsRisky = IsRisky(c.Id) })
        .ToList();

    public CustomerInfo UpdateContact(Guid customerId, string? phone, string? email) =>
        throw new NotImplementedException();

    public IReadOnlyList<MergeSuggestionInfo> ListMergeSuggestions() => [];

    public CustomerDetail ConfirmMerge(Guid suggestionId) => throw new NotImplementedException();

    public void RejectMerge(Guid suggestionId) => throw new NotImplementedException();
}