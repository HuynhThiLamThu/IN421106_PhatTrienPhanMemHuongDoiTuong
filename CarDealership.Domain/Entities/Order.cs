using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Domain.Entities
{
    public class Order
    {
        public string Id { get; private set; }
        public Customer Customer { get; private set; }
        public Car Car { get; private set; }
        public string CustomerId { get; private set; } = string.Empty;
        public string CarId { get; private set; } = string.Empty;
        public decimal TotalAmount { get; private set; }

        private readonly List<OrderStatusChange> _changes = new();
        public IReadOnlyCollection<OrderStatusChange> Changes => _changes.AsReadOnly();
        public OrderStatus Status { get; private set; }

        private Order() { Id = string.Empty; Customer = null!; Car = null!; }

        private Order(string id, Customer customer, Car car)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Mã đơn hàng không được để trống.");

            Customer = customer
                ?? throw new ArgumentNullException(nameof(customer));

            Car = car
                ?? throw new ArgumentNullException(nameof(car));

            Id = id;
            CustomerId = customer.Id;
            CarId = car.Id;
            TotalAmount = car.Price;
            Status = OrderStatus.Pending;
            _changes.Add(OrderStatusChange.Create(id, Status));
        }

        public static Order Create(string id, Customer customer, Car car)
            => new(id, customer, car);

        public void Confirm() => ChangeStatus(OrderStatus.Confirmed);
        public void Cancel() => ChangeStatus(OrderStatus.Cancelled);

        private void ChangeStatus(OrderStatus next)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Chỉ đơn đang chờ mới có thể thay đổi trạng thái.");
            Status = next;
            _changes.Add(OrderStatusChange.Create(Id, next));
        }
    }
}
