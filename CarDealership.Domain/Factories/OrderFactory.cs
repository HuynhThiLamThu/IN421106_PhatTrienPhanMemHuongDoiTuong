using CarDealership.Domain.Entities;
using CarDealership.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Domain.Factories
{
    public class OrderFactory : IOrderFactory
    {
        public Order CreateOrder(
            string orderId,
            Customer customer,
            Car car)
        {
            return Order.Create(orderId, customer, car);
        }
    }
}
