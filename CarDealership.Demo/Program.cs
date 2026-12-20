using CarDealership.Domain.Entities;
using CarDealership.Domain.Factories;

var car = Car.Create("CAR001", "Toyota", "Camry", 850_000_000m);
var customer = Customer.Create("CUS001", "Nguyen Van A", "0900000000");
var order = new OrderFactory().CreateOrder("ORD001", customer, car);
Console.WriteLine($"{order.Id} | {customer.FullName} | {car.Model} | {order.TotalAmount:N0} VND | {order.Status}");
order.Confirm();
foreach (var change in order.Changes)
    Console.WriteLine($"{change.ChangedAt:O} {change.Status}");
try { order.Cancel(); }
catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
