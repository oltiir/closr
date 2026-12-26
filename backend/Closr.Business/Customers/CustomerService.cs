using Closr.Business.Inbox.Channels;
using Closr.Data.Customers;

namespace Closr.Business.Customers;


public class CustomerService(ICustomerRepository customers, IMergeSuggestionRepository suggestions)
    : ICustomerService
{
    public CustomerInfo ResolveCustomer(Channel channel, string handle)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(handle);
        handle = handle.Trim();

        var customer = customers.FindByHandle(channel.ToString(), handle);

        if (customer is null)
        {
            customer = new Customer { Id = Guid.NewGuid(), Name = handle };
            customer.Identities.Add(new ChannelIdentity
            {
                Id = Guid.NewGuid(),
                CustomerId = customer.Id,
                Channel = channel.ToString(),
                Handle = handle
            });

            customers.Add(customer);
            customers.Save();
        }

        return ToInfo(customer);
    }

    public bool IsRisky(Guid customerId) => Find(customerId)?.RiskFlags.Count > 0;

    public void RecordOrderOutcome(Guid customerId, int orderNumber, DeliveryOutcome outcome)
    {
        var customer = Require(customerId);


        if (outcome != DeliveryOutcome.Refused || customer.RiskFlags.Any(f => f.OrderNumber == orderNumber))
        {
            return;
        }

        customer.RiskFlags.Add(new RiskFlag
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            Reason = $"Refused order #{orderNumber}",
            OrderNumber = orderNumber,
            CreatedAt = DateTime.UtcNow
        });
        customers.Save();
    }

    public CustomerDetail? GetCustomer(Guid customerId)
    {
        var customer = Find(customerId);
        return customer is null ? null : ToDetail(customer);
    }

    public IReadOnlyList<CustomerInfo> ListCustomers(string? search) =>
        customers.List(search).Select(ToInfo).ToList();

    public CustomerInfo UpdateContact(Guid customerId, string? phone, string? email)
    {
        var customer = Require(customerId);

        var normalized = PhoneNumber.Normalize(phone);
        customer.Phone = normalized.Length == 0 ? null : normalized;
        customer.Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        SuggestMerges(customer);
        customers.Save();

        return ToInfo(customer);
    }

    public IReadOnlyList<MergeSuggestionInfo> ListMergeSuggestions() =>
        suggestions.ListPending()
            .Select(s => new MergeSuggestionInfo(
                s.Id,
                ToInfo(Require(s.CustomerId)),
                ToInfo(Require(s.DuplicateId)),
                s.MatchedOn,
                Enum.Parse<MergeSuggestionStatus>(s.Status)))
            .ToList();

    public CustomerDetail ConfirmMerge(Guid suggestionId)
    {
        var suggestion = RequirePending(suggestionId);
        var keep = Require(suggestion.CustomerId);
        var duplicate = Require(suggestion.DuplicateId);

        if (keep.Id != duplicate.Id)
        {
           
            foreach (var identity in duplicate.Identities.ToList())
            {
                identity.CustomerId = keep.Id;
            }

            foreach (var flag in duplicate.RiskFlags.ToList())
            {
                flag.CustomerId = keep.Id;
            }

            keep.Phone ??= duplicate.Phone;
            keep.Email ??= duplicate.Email;
            duplicate.MergedIntoId = keep.Id;
        }

        suggestion.Status = nameof(MergeSuggestionStatus.Confirmed);
        customers.Save();

        return ToDetail(Require(keep.Id));
    }

    public void RejectMerge(Guid suggestionId)
    {
        RequirePending(suggestionId).Status = nameof(MergeSuggestionStatus.Rejected);
        suggestions.Save();
    }

    private void SuggestMerges(Customer customer)
    {
        foreach (var other in customers.FindByPhoneOrEmail(customer.Phone, customer.Email))
        {
            if (other.Id == customer.Id || suggestions.ExistsForPair(other.Id, customer.Id))
            {
                continue;
            }

           
            suggestions.Add(new MergeSuggestion
            {
                Id = Guid.NewGuid(),
                CustomerId = other.Id,
                DuplicateId = customer.Id,
                MatchedOn = customer.Phone is not null && other.Phone == customer.Phone ? "phone" : "email",
                Status = nameof(MergeSuggestionStatus.Pending)
            });
        }
    }

   
    private Customer? Find(Guid customerId)
    {
        var customer = customers.Get(customerId);

        while (customer?.MergedIntoId is Guid keptId)
        {
            customer = customers.Get(keptId);
        }

        return customer;
    }

    private Customer Require(Guid customerId) =>
        Find(customerId) ?? throw new KeyNotFoundException($"Customer {customerId} does not exist.");

    private MergeSuggestion RequirePending(Guid suggestionId)
    {
        var suggestion = suggestions.Get(suggestionId)
            ?? throw new KeyNotFoundException($"Merge suggestion {suggestionId} does not exist.");

        if (suggestion.Status != nameof(MergeSuggestionStatus.Pending))
        {
            throw new InvalidOperationException("This merge suggestion is already closed.");
        }

        return suggestion;
    }

    private static CustomerInfo ToInfo(Customer c) =>
        new(c.Id, c.Name, c.Phone, c.Email, c.RiskFlags.Count > 0);

    private static CustomerDetail ToDetail(Customer c) =>
        new(ToInfo(c),
            c.Identities.Select(i => new ChannelIdentityInfo(Enum.Parse<Channel>(i.Channel), i.Handle)).ToList(),
            c.RiskFlags.OrderByDescending(f => f.CreatedAt)
                .Select(f => new RiskFlagInfo(f.Reason, f.OrderNumber, f.CreatedAt)).ToList());
}