using CarDealership.Domain.Entities;

namespace CarDealership.Application;

public class CarService(ICarRepository cars, IUnitOfWork work)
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

    private static CarDto Map(Car car) => new(car.Id, car.Brand, car.Model, car.Price);
}
