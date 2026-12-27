using Closr.Business.Customers;
using Closr.Business.Inbox.Channels;
using Closr.Data.Customers;

namespace Closr.Tests.Customers;

public class CustomerServiceTests
{
    private readonly InMemoryCustomerRepository _customers = new();
    private readonly InMemoryMergeSuggestionRepository _suggestions = new();
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _service = new CustomerService(_customers, _suggestions);
    }

    [Theory]
    [InlineData("049 000 222")]
    [InlineData("+383 49 000 222")]
    [InlineData("00383-49-000-222")]
    public void Normalize_DifferentFormats_GiveSameNumber(string phone)
    {
        Assert.Equal("049000222", PhoneNumber.Normalize(phone));
    }

    [Fact]
    public void ResolveCustomer_SameHandle_ReturnsSameCustomer()
    {
        var first = _service.ResolveCustomer(Channel.Instagram, "@arta");
        var second = _service.ResolveCustomer(Channel.Instagram, " @ARTA ");

        Assert.Equal(first.Id, second.Id);
        Assert.Single(_service.ListCustomers(null));
    }

    [Fact]
    public void UpdateContact_PhoneOfAnotherCustomer_SuggestsOneMergeAndMergesNothing()
    {
        var (first, second) = TwoCustomersWithSamePhone();
        _service.UpdateContact(second.Id, "049 000 222", null);

        var suggestion = Assert.Single(_service.ListMergeSuggestions());
        Assert.Equal(first.Id, suggestion.Customer.Id);
        Assert.Equal(second.Id, suggestion.Duplicate.Id);
        Assert.Equal(2, _service.ListCustomers(null).Count);
    }

    [Fact]
    public void ConfirmMerge_KeepsOneCustomerWithBothAccounts()
    {
        var (first, _) = TwoCustomersWithSamePhone();
        var suggestion = Assert.Single(_service.ListMergeSuggestions());

        var merged = _service.ConfirmMerge(suggestion.Id);

        Assert.Equal(first.Id, merged.Customer.Id);
        Assert.Equal(2, merged.Identities.Count);
        Assert.Single(_service.ListCustomers(null));
        Assert.Empty(_service.ListMergeSuggestions());
        Assert.Equal(first.Id, _service.ResolveCustomer(Channel.Instagram, "@blerim_g").Id);
    }

    [Fact]
    public void RecordOrderOutcome_RefusedTwice_AddsOneRiskFlag()
    {
        var customer = _service.ResolveCustomer(Channel.Instagram, "@arta");

        _service.RecordOrderOutcome(customer.Id, 1044, DeliveryOutcome.Refused);
        _service.RecordOrderOutcome(customer.Id, 1044, DeliveryOutcome.Refused);

        Assert.True(_service.IsRisky(customer.Id));
        Assert.Single(_service.GetCustomer(customer.Id)!.RiskFlags);
    }

    private (CustomerInfo First, CustomerInfo Second) TwoCustomersWithSamePhone()
    {
        var first = _service.ResolveCustomer(Channel.WhatsApp, "+383 49 000 222");
        _service.UpdateContact(first.Id, "+383 49 000 222", null);

        var second = _service.ResolveCustomer(Channel.Instagram, "@blerim_g");
        _service.UpdateContact(second.Id, "049 000 222", null);

        return (first, second);
    }
}

/// <summary>Keeps customers in a list, like the real repository keeps them in the database.</summary>
public class InMemoryCustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers = [];

    public Customer? FindByHandle(string channel, string handle) =>
        _customers.FirstOrDefault(c => c.Identities.Any(i =>
            i.Channel == channel && i.Handle.Equals(handle, StringComparison.OrdinalIgnoreCase)));

    public Customer? Get(Guid id) => _customers.FirstOrDefault(c => c.Id == id);

    public IReadOnlyList<Customer> FindByPhoneOrEmail(string? phone, string? email) =>
        _customers
            .Where(c => c.MergedIntoId == null)
            .Where(c => (phone != null && c.Phone == phone)
                || (email != null && string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            .ToList();

    public IReadOnlyList<Customer> List(string? search) =>
        _customers.Where(c => c.MergedIntoId == null).ToList();

    public void Add(Customer customer) => _customers.Add(customer);

    // The database moves an account or a flag when its CustomerId changes, so we do the same here.
    public void Save()
    {
        var identities = _customers.SelectMany(c => c.Identities).ToList();
        var flags = _customers.SelectMany(c => c.RiskFlags).ToList();

        foreach (var customer in _customers)
        {
            customer.Identities = identities.Where(i => i.CustomerId == customer.Id).ToList();
            customer.RiskFlags = flags.Where(f => f.CustomerId == customer.Id).ToList();
        }
    }
}

public class InMemoryMergeSuggestionRepository : IMergeSuggestionRepository
{
    private readonly List<MergeSuggestion> _suggestions = [];

    public MergeSuggestion? Get(Guid id) => _suggestions.FirstOrDefault(s => s.Id == id);

    public IReadOnlyList<MergeSuggestion> ListPending() =>
        _suggestions.Where(s => s.Status == "Pending").ToList();

    public bool ExistsForPair(Guid customerId, Guid duplicateId) =>
        _suggestions.Any(s =>
            (s.CustomerId == customerId && s.DuplicateId == duplicateId)
            || (s.CustomerId == duplicateId && s.DuplicateId == customerId));

    public void Add(MergeSuggestion suggestion) => _suggestions.Add(suggestion);

    public void Save()
    {
    }
}