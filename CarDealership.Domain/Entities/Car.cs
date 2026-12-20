using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership.Domain.Entities
{
    public class Car
    {
        public string Id { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public decimal Price { get; private set; }

        private Car() { Id = Brand = Model = string.Empty; }

        private Car(string id, string brand, string model, decimal price)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Mã xe không được để trống.");

            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Hãng xe không được để trống.");

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Tên dòng xe không được để trống.");

            if (price <= 0)
                throw new ArgumentException("Giá xe phải lớn hơn 0.");

            Id = id;
            Brand = brand;
            Model = model;
            Price = price;
        }

        public static Car Create(string id, string brand, string model, decimal price)
            => new(id, brand, model, price);

        public void UpdatePrice(decimal price)
        {
            if (price <= 0) throw new ArgumentException("Giá xe phải lớn hơn 0.");
            Price = price;
        }

        public void UpdateDetails(string brand, string model, decimal price)
        {
            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Hãng và dòng xe không được để trống.");
            UpdatePrice(price);
            Brand = brand;
            Model = model;
        }
    }
}
