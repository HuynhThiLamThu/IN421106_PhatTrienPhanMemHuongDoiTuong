using CarDealership.Application;
using CarDealership.Domain.Entities;
using CarDealership.Domain.Factories;
using CarDealership.Domain.Interfaces;
using Moq;
using Xunit;

namespace CarDealership.Tests;

public class DealershipServiceTests
{
    private readonly Mock<ICarRepository> cars = new();
    private readonly Mock<ICustomerRepository> customers = new();
    private readonly Mock<IOrderRepository> orders = new();
    private readonly Mock<IUnitOfWork> work = new();
    private CarService CarService => new(cars.Object, work.Object);
    private OrderService OrderService => new(cars.Object, customers.Object, orders.Object, work.Object, new OrderFactory());
    private static Car Car() => global::CarDealership.Domain.Entities.Car.Create("C1", "Toyota", "Camry", 100m);
    private static Customer Customer() => global::CarDealership.Domain.Entities.Customer.Create("U1", "An", "0900000000");

    [Fact]
    public async Task CreateCar_SavesAndReturnsDto()
    {
        var dto = await CarService.CreateCarAsync(new("C1", "Toyota", "Camry", 100m), default);
        Assert.Equal("C1", dto.Id);
        cars.Verify(x => x.AddAsync(It.Is<Car>(c => c.Id == "C1"), default), Times.Once);
        work.Verify(x => x.SaveAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateCar_Duplicate_DoesNotSave()
    {
        cars.Setup(x => x.GetAsync("C1", default)).ReturnsAsync(Car());
        await Assert.ThrowsAsync<DuplicateEntityException>(() => CarService.CreateCarAsync(new("C1", "Toyota", "Camry", 100m), default));
        work.Verify(x => x.SaveAsync(default), Times.Never);
    }

    [Fact]
    public async Task CreateCar_InvalidPrice_Fails()
        => await Assert.ThrowsAsync<ArgumentException>(() => CarService.CreateCarAsync(new("C1", "Toyota", "Camry", 0), default));

    [Fact]
    public async Task GetCar_Missing_ReturnsNotFoundException()
        => await Assert.ThrowsAsync<MissingEntityException>(() => CarService.GetCarAsync("missing", default));

    [Fact]
    public async Task ListCars_InvalidPage_Fails()
        => await Assert.ThrowsAsync<ArgumentException>(() => CarService.ListCarsAsync(null, 0, 10, default));

    [Fact]
    public async Task ListCars_MapsPage()
    {
        cars.Setup(x => x.PageAsync("Toyota", 1, 10, default))
            .ReturnsAsync(new Page<Car>([Car()], 1, 1, 10));
        var page = await CarService.ListCarsAsync("Toyota", 1, 10, default);
        Assert.Equal("C1", Assert.Single(page.Items).Id);
        Assert.Equal(1, page.Total);
    }

    [Fact]
    public async Task UpdatePrice_ChangesCarAndSaves()
    {
        var car = Car();
        cars.Setup(x => x.GetAsync("C1", default)).ReturnsAsync(car);
        Assert.Equal(120m, (await CarService.UpdatePriceAsync("C1", 120m, default)).Price);
        work.Verify(x => x.SaveAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_UsesCarPriceAndSaves()
    {
        cars.Setup(x => x.GetAsync("C1", default)).ReturnsAsync(Car());
        customers.Setup(x => x.GetAsync("U1", default)).ReturnsAsync(Customer());
        var order = await OrderService.CreateOrderAsync(new("O1", "U1", "C1"), default);
        Assert.Equal(100m, order.TotalAmount);
        Assert.Equal(OrderStatus.Pending, order.Status);
        orders.Verify(x => x.AddAsync(It.Is<Order>(o => o.Id == "O1"), default), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_WithFactory_UsesFactoryResult()
    {
        // Arrange
        var car = Car();
        var customer = Customer();
        var order = Order.Create("O1", customer, car);
        var factory = new Mock<IOrderFactory>();
        cars.Setup(x => x.GetAsync("C1", default)).ReturnsAsync(car);
        customers.Setup(x => x.GetAsync("U1", default)).ReturnsAsync(customer);
        factory.Setup(x => x.CreateOrder("O1", customer, car)).Returns(order);
        var service = new OrderService(cars.Object, customers.Object, orders.Object, work.Object, factory.Object);
        // Act
        var result = await service.CreateOrderAsync(new("O1", "U1", "C1"), default);
        // Assert
        Assert.Equal("O1", result.Id);
        factory.Verify(x => x.CreateOrder("O1", customer, car), Times.Once);
        orders.Verify(x => x.AddAsync(order, default), Times.Once);
    }

    [Fact]
    public async Task CreateOrder_MissingCustomer_Fails()
        => await Assert.ThrowsAsync<MissingEntityException>(() => OrderService.CreateOrderAsync(new("O1", "U1", "C1"), default));

    [Fact]
    public async Task ConfirmOrder_RecordsHistory()
    {
        var order = Order.Create("O1", Customer(), Car());
        orders.Setup(x => x.GetAsync("O1", default)).ReturnsAsync(order);
        Assert.Equal(OrderStatus.Confirmed, (await OrderService.ConfirmAsync("O1", default)).Status);
        Assert.Equal(2, order.Changes.Count);
        work.Verify(x => x.SaveAsync(default), Times.Once);
    }

    [Fact]
    public async Task CancelConfirmedOrder_Fails()
    {
        var order = Order.Create("O1", Customer(), Car());
        order.Confirm();
        orders.Setup(x => x.GetAsync("O1", default)).ReturnsAsync(order);
        await Assert.ThrowsAsync<InvalidOperationException>(() => OrderService.CancelAsync("O1", default));
        work.Verify(x => x.SaveAsync(default), Times.Never);
    }
}
