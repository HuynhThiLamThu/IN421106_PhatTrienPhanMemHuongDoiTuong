using CarDealership.Application;
using CarDealership.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Infrastructure;

public class EfRepositories(DealershipDbContext db) : ICarRepository, ICustomerRepository,
    IOrderRepository, IUnitOfWork
{
    Task<Car?> ICarRepository.GetAsync(string id, CancellationToken ct) => db.Cars.FindAsync([id], ct).AsTask();
    Task<Customer?> ICustomerRepository.GetAsync(string id, CancellationToken ct) => db.Customers.FindAsync([id], ct).AsTask();
    Task<Order?> IOrderRepository.GetAsync(string id, CancellationToken ct) => db.Orders
        .Include(x => x.Changes).FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<Page<Car>> PageAsync(string? search, int page, int size, CancellationToken ct)
    {
        var query = db.Cars.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Brand.Contains(search) || x.Model.Contains(search));
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Id).Skip(checked((page - 1) * size)).Take(size).ToListAsync(ct);
        return new(items, total, page, size);
    }

    public async Task AddAsync(Car car, CancellationToken ct) => await db.Cars.AddAsync(car, ct);
    public async Task AddAsync(Customer customer, CancellationToken ct) => await db.Customers.AddAsync(customer, ct);
    public async Task AddAsync(Order order, CancellationToken ct) => await db.Orders.AddAsync(order, ct);
    public void Remove(Car car) => db.Cars.Remove(car);
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
