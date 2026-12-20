using CarDealership.Domain.Entities;

namespace CarDealership.Application;

public class DealershipService(ICarRepository cars, ICustomerRepository customers,
    IOrderRepository orders, IUnitOfWork work)
{
    public async Task<CarDto> CreateCarAsync(CreateCar command, CancellationToken ct)
    {
        var car = Car.Create(command.Id, command.Brand, command.Model, command.Price);
        if (await cars.GetAsync(car.Id, ct) is not null) throw new DuplicateEntityException("Mã xe đã tồn tại.");
        await cars.AddAsync(car, ct);
        await work.SaveAsync(ct);
        return Map(car);
    }

    public async Task<CarDto> GetCarAsync(string id, CancellationToken ct)
        => Map(await cars.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy xe."));

    public async Task<Page<CarDto>> ListCarsAsync(string? search, int page, int size, CancellationToken ct)
    {
        if (page < 1 || size < 1 || size > 100) throw new ArgumentException("Trang và kích thước trang không hợp lệ.");
        var result = await cars.PageAsync(search, page, size, ct);
        return new(result.Items.Select(Map).ToList(), result.Total, page, size);
    }

    public async Task<CarDto> UpdatePriceAsync(string id, decimal price, CancellationToken ct)
    {
        var car = await cars.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy xe.");
        car.UpdatePrice(price);
        await work.SaveAsync(ct);
        return Map(car);
    }

    public async Task<CarDto> UpdateCarAsync(string id, string brand, string model, decimal price, CancellationToken ct)
    {
        var car = await cars.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy xe.");
        car.UpdateDetails(brand, model, price);
        await work.SaveAsync(ct);
        return Map(car);
    }

    public async Task DeleteCarAsync(string id, CancellationToken ct)
    {
        var car = await cars.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy xe.");
        cars.Remove(car);
        await work.SaveAsync(ct);
    }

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

    public async Task<OrderDto> CreateOrderAsync(CreateOrder command, CancellationToken ct)
    {
        if (await orders.GetAsync(command.Id, ct) is not null) throw new DuplicateEntityException("Mã đơn đã tồn tại.");
        var customer = await customers.GetAsync(command.CustomerId, ct) ?? throw new MissingEntityException("Không tìm thấy khách.");
        var car = await cars.GetAsync(command.CarId, ct) ?? throw new MissingEntityException("Không tìm thấy xe.");
        var order = Order.Create(command.Id, customer, car);
        await orders.AddAsync(order, ct);
        await work.SaveAsync(ct);
        return Map(order);
    }

    public async Task<OrderDto> GetOrderAsync(string id, CancellationToken ct)
        => Map(await orders.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy đơn."));

    public async Task<OrderDto> ChangeOrderAsync(string id, bool confirm, CancellationToken ct)
    {
        var order = await orders.GetAsync(id, ct) ?? throw new MissingEntityException("Không tìm thấy đơn.");
        if (confirm) order.Confirm(); else order.Cancel();
        await work.SaveAsync(ct);
        return Map(order);
    }

    private static CarDto Map(Car car) => new(car.Id, car.Brand, car.Model, car.Price);
    private static OrderDto Map(Order order) => new(order.Id, order.CustomerId, order.CarId, order.TotalAmount, order.Status);
}
