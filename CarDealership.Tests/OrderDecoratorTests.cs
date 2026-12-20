using CarDealership.Domain.Decorators;
using CarDealership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Tests
{
    public class OrderDecoratorTests
    {
        [Fact]
        public void ExtendedWarranty_AddsWarrantyPrice()
        {
            var customer = Customer.Create(
                "CUS001", "Nguyen Van A", "0900000000");

            var car = Car.Create(
                "CAR001", "Toyota", "Camry", 850000000m);

            var order = Order.Create("ORD001", customer, car);

            var basicService = new BasicOrderService(order);

            var warrantyService = new ExtendedWarrantyDecorator(
                basicService, 15000000m);

            Assert.Equal(865000000m, warrantyService.GetTotalPrice());
            Assert.Contains("Bảo hành mở rộng", warrantyService.Description);
        }
    }
}
