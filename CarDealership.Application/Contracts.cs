using CarDealership.Domain.Entities;

namespace CarDealership.Application;

public record Page<T>(IReadOnlyList<T> Items, int Total, int Number, int Size);
public record CarDto(string Id, string Brand, string Model, decimal Price);
public record CustomerDto(string Id, string FullName, string Phone);
public record OrderDto(string Id, string CustomerId, string CarId, decimal TotalAmount, OrderStatus Status);
public record RevenueDto(string CarId, string Model, int Sold, decimal Revenue);
public record CreateCar(string Id, string Brand, string Model, decimal Price);
public record CreateCustomer(string Id, string FullName, string Phone);
public record CreateOrder(string Id, string CustomerId, string CarId);

public interface ICarRepository
{
    Task<Car?> GetAsync(string id, CancellationToken ct);
    Task<Page<Car>> PageAsync(string? search, int page, int size, CancellationToken ct);
    Task AddAsync(Car car, CancellationToken ct);
    void Remove(Car car);
}
public interface ICustomerRepository
{
    Task<Customer?> GetAsync(string id, CancellationToken ct);
    Task AddAsync(Customer customer, CancellationToken ct);
}
public interface IOrderRepository
{
    Task<Order?> GetAsync(string id, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
}
public interface IUnitOfWork
{
    Task SaveAsync(CancellationToken ct);
}
public interface IRevenueReader
{
    Task<IReadOnlyList<RevenueDto>> ReadAsync(CancellationToken ct);
}

public sealed class MissingEntityException(string message) : Exception(message);
public sealed class DuplicateEntityException(string message) : Exception(message);
