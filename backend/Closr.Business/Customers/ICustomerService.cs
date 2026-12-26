using Closr.Business.Inbox.Channels;

namespace Closr.Business.Customers;

public interface ICustomerService
{
    
    CustomerInfo ResolveCustomer(Channel channel, string handle);


    bool IsRisky(Guid customerId);

   
    void RecordOrderOutcome(Guid customerId, int orderNumber, DeliveryOutcome outcome);

    CustomerDetail? GetCustomer(Guid customerId);

    IReadOnlyList<CustomerInfo> ListCustomers(string? search);

    CustomerInfo UpdateContact(Guid customerId, string? phone, string? email);

    IReadOnlyList<MergeSuggestionInfo> ListMergeSuggestions();

  
    CustomerDetail ConfirmMerge(Guid suggestionId);

    void RejectMerge(Guid suggestionId);
}