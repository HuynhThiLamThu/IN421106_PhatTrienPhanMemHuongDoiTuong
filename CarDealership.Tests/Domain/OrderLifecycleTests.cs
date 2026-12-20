using CarDealership.Domain.Entities;
using Xunit;

namespace CarDealership.Tests.Domain;

public class OrderLifecycleTests
{
    private static Order CreateOrder()
    {
        var car = Car.Create("C1", "Toyota", "Camry", 100m);
        var customer = Customer.Create("U1", "An", "0900000000");
        return Order.Create("O1", customer, car);
    }

    [Fact]
    public void Create_WithValidData_StartsPending()
    {
        // Arrange
        var order = CreateOrder();
        // Act
        var change = Assert.Single(order.Changes);
        // Assert
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(order.Id, change.OrderId);
        Assert.Equal(OrderStatus.Pending, change.Status);
    }

    [Fact]
    public void Confirm_WhenPending_RecordsConfirmation()
    {
        // Arrange
        var order = CreateOrder();
        // Act
        order.Confirm();
        // Assert
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(2, order.Changes.Count);
    }

    [Fact]
    public void Cancel_WhenPending_RecordsCancellation()
    {
        // Arrange
        var order = CreateOrder();
        // Act
        order.Cancel();
        // Assert
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(2, order.Changes.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Confirm_WhenAlreadyFinished_Throws(bool confirmFirst)
    {
        // Arrange
        var order = CreateOrder();
        if (confirmFirst) order.Confirm(); else order.Cancel();
        // Act
        var act = () => order.Confirm();
        // Assert
        Assert.Throws<InvalidOperationException>(act);
        Assert.Equal(2, order.Changes.Count);
    }
}
