using CarDealership.Domain.Decorators;
using CarDealership.Domain.Entities;
using CarDealership.Domain.Factories;
using CarDealership.Domain.Observers;
using CarDealership.Domain.Strategies;
using Xunit;

namespace CarDealership.Tests.Domain;

public class OrderPatternsTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 10)]
    [InlineData(100, 100)]
    public void PercentageDiscount_WithValidRate_ReturnsDiscount(int rate, int expected)
    {
        // Arrange
        var strategy = new PercentageDiscountStrategy(rate);
        // Act
        var discount = strategy.CalculateDiscount(100m);
        // Assert
        Assert.Equal((decimal)expected, discount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void PercentageDiscount_WithInvalidRate_Throws(int rate)
    {
        // Arrange
        // Act
        var act = () => new PercentageDiscountStrategy(rate);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Warranty_WithNegativeFee_Throws()
    {
        // Arrange
        var order = new OrderFactory().CreateOrder("O1",
            Customer.Create("U1", "An", "0900000000"), Car.Create("C1", "Toyota", "Camry", 100m));
        var basic = new BasicOrderService(order);
        // Act
        var act = () => new ExtendedWarrantyDecorator(basic, -1m);
        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Notify_SameObserverSubscribedTwice_DeliversOnce()
    {
        // Arrange
        var notifier = new OrderStatusNotifier();
        var observer = new OrderLogObserver();
        notifier.Subscribe(observer);
        notifier.Subscribe(observer);
        // Act
        notifier.Notify("O1", "Confirmed");
        // Assert
        Assert.Single(observer.Messages);
    }
}
