using CarDealership.Domain.Observers;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Tests
{
    public class OrderObserverTests
    {
        [Fact]
        public void Notify_StatusChanged_ObserverReceivesMessage()
        {
            // Arrange
            var notifier = new OrderStatusNotifier();
            var observer = new OrderLogObserver();

            notifier.Subscribe(observer);

            // Act
            notifier.Notify("ORD001", "Đã xác nhận");

            // Assert
            Assert.Single(observer.Messages);
            Assert.Contains("ORD001", observer.Messages[0]);
            Assert.Contains("Đã xác nhận", observer.Messages[0]);
        }

        [Fact]
        public void Unsubscribe_ObserverDoesNotReceiveMessage()
        {
            var notifier = new OrderStatusNotifier();
            var observer = new OrderLogObserver();

            notifier.Subscribe(observer);
            notifier.Unsubscribe(observer);

            notifier.Notify("ORD001", "Đã xác nhận");

            Assert.Empty(observer.Messages);
        }
    }
}
