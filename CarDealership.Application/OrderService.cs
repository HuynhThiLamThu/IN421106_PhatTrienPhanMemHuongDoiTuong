using CarDealership.Domain.Entities;
using CarDealership.Domain.Interfaces;

namespace CarDealership.Application;

public class OrderService(ICarRepository cars, ICustomerRepository customers, IOrderRepository orders,
    IUnitOfWork work, IOrderFactory factory)
{
    public async Task<OrderDto> CreateOrderAsync(CreateOrder command, CancellationToken ct)
    {
        if (await orders.GetAsync(command.Id, ct) is not null) throw new DuplicateEntityException("Mã đơn đã tồn tại.");
        var customer = await customers.GetAsync(command.CustomerId, ct) ?? throw new MissingEntityException("Không tìm thấy khách.");
        var car = await cars.GetAsync(command.CarId, ct) ?? throw new MissingEntityException("Không tìm thấy xe.");
        var order = factory.CreateOrder(command.Id, customer, car);
        await orders.AddAsync(order, ct);
        await work.SaveAsync(ct);
        return Map(order);
    }

    public async Task<OrderDto> GetOrderAsync(string id, CancellationToken ct)
        => Map(await orders.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy đơn."));

    public Task<OrderDto> ConfirmAsync(string id, CancellationToken ct) => ChangeAsync(id, order => order.Confirm(), ct);
    public Task<OrderDto> CancelAsync(string id, CancellationToken ct) => ChangeAsync(id, order => order.Cancel(), ct);

    private async Task<OrderDto> ChangeAsync(string id, Action<Order> change, CancellationToken ct)
    {
        var order = await orders.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy đơn.");
        change(order);
        await work.SaveAsync(ct);
        return Map(order);
    }

    private static OrderDto Map(Order order) => new(order.Id, order.CustomerId, order.CarId, order.TotalAmount, order.Status);
}
