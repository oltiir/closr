namespace Closr.Data.Customers;

public interface ICustomerRepository
{
    Customer? FindByHandle(string channel, string handle);

    Customer? Get(Guid id);

    IReadOnlyList<Customer> FindByPhoneOrEmail(string? phone, string? email);

    IReadOnlyList<Customer> List(string? search);

    void Add(Customer customer);

    void Save();
}