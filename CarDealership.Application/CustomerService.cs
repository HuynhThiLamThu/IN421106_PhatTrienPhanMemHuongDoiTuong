using CarDealership.Domain.Entities;

namespace CarDealership.Application;

public class CustomerService(ICustomerRepository customers, IUnitOfWork work)
{
    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomer command, CancellationToken ct)
    {
        var customer = Customer.Create(command.Id, command.FullName, command.Phone);
        if (await customers.GetAsync(customer.Id, ct) is not null) throw new DuplicateEntityException("Mã khách đã tồn tại.");
        await customers.AddAsync(customer, ct);
        await work.SaveAsync(ct);
        return new(customer.Id, customer.FullName, customer.Phone);
    }

    public async Task<CustomerDto> GetCustomerAsync(string id, CancellationToken ct)
    {
        var customer = await customers.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy khách.");
        return new(customer.Id, customer.FullName, customer.Phone);
    }
}
