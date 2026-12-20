using CarDealership.Domain.Entities;
using CarDealership.Domain.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Tests
{
    public class OrderFactoryTests
    {
        [Fact]
        public void CreateOrder_WithValidData_ReturnsCorrectOrder()
        {
            // Arrange
            var customer = Customer.Create(
                "CUS001",
                "Nguyen Van A",
                "0900000000");

            var car = Car.Create(
                "CAR001",
                "Toyota",
                "Camry",
                850000000m);

            var factory = new OrderFactory();

            // Act
            var order = factory.CreateOrder(
                "ORD001",
                customer,
                car);

            // Assert
            Assert.NotNull(order);
            Assert.Equal("ORD001", order.Id);
            Assert.Equal(customer, order.Customer);
            Assert.Equal(car, order.Car);
            Assert.Equal(850000000m, order.TotalAmount);
        }
    }
}
