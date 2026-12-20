using CarDealership.Domain.Entities;
using Xunit;

namespace CarDealership.Tests.Domain;

public class CarTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithNonPositivePrice_Throws(int price)
    {
        // Arrange
        var value = (decimal)price;
        // Act
        var act = () => Car.Create("C1", "Toyota", "Camry", value);
        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void UpdateDetails_WithInvalidPrice_PreservesPreviousDetails()
    {
        // Arrange
        var car = Car.Create("C1", "Toyota", "Camry", 100m);
        // Act
        var act = () => car.UpdateDetails("Honda", "City", 0m);
        // Assert
        Assert.Throws<ArgumentException>(act);
        Assert.Equal("Toyota", car.Brand);
        Assert.Equal(100m, car.Price);
    }
}
