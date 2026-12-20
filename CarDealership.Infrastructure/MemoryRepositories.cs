using System.Collections.Concurrent;
using CarDealership.Application;
using CarDealership.Domain.Entities;

namespace CarDealership.Infrastructure;

public class MemoryRepositories : ICarRepository, ICustomerRepository, IOrderRepository, IUnitOfWork, IRevenueReader
{
    private readonly ConcurrentDictionary<string, Car> _cars = new();
    private readonly ConcurrentDictionary<string, Customer> _customers = new();
    private readonly ConcurrentDictionary<string, Order> _orders = new();

    Task<Car?> ICarRepository.GetAsync(string id, CancellationToken ct) => Task.FromResult(_cars.GetValueOrDefault(id));
    Task<Customer?> ICustomerRepository.GetAsync(string id, CancellationToken ct) => Task.FromResult(_customers.GetValueOrDefault(id));
    Task<Order?> IOrderRepository.GetAsync(string id, CancellationToken ct) => Task.FromResult(_orders.GetValueOrDefault(id));

    public Task<Page<Car>> PageAsync(string? search, int page, int size, CancellationToken ct)
    {
        var query = _cars.Values.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Brand.Contains(search) || x.Model.Contains(search));
        var all = query.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
        return Task.FromResult(new Page<Car>(all.Skip(checked((page - 1) * size)).Take(size).ToList(), all.Count, page, size));
    }

    public Task AddAsync(Car car, CancellationToken ct) => Add(_cars, car.Id, car);
    public Task AddAsync(Customer customer, CancellationToken ct) => Add(_customers, customer.Id, customer);
    public Task AddAsync(Order order, CancellationToken ct) => Add(_orders, order.Id, order);
    private static Task Add<T>(ConcurrentDictionary<string, T> store, string id, T item)
    {
        if (!store.TryAdd(id, item)) throw new DuplicateEntityException("Mã đã tồn tại.");
        return Task.CompletedTask;
    }
    public void Remove(Car car)
    {
        if (_orders.Values.Any(x => x.CarId == car.Id)) throw new InvalidOperationException("Xe đã có đơn hàng.");
        _cars.TryRemove(car.Id, out _);
    }
    public Task SaveAsync(CancellationToken ct) => Task.CompletedTask;
    public Task<IReadOnlyList<RevenueDto>> ReadAsync(CancellationToken ct)
    {
        var rows = _cars.Values.OrderBy(c => c.Id).Select(c =>
        {
            var orders = _orders.Values.Where(o => o.CarId == c.Id && o.Status == OrderStatus.Confirmed).ToList();
            return new RevenueDto(c.Id, c.Model, orders.Count, orders.Sum(o => o.TotalAmount));
        }).ToList();
        return Task.FromResult<IReadOnlyList<RevenueDto>>(rows);
    }
}
