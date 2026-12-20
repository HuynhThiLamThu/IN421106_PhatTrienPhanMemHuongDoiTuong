using CarDealership.Domain.Entities;

namespace CarDealership.Domain.Interfaces;

public interface IOrderFactory
{
    Order CreateOrder(string orderId, Customer customer, Car car);
}
