using CleanArchitectureUserApi.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureUserApi.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public string? ImageUrl1 { get; private set; }
        public string? ImageUrl2 { get; private set; }
        public string? ImageUrl3 { get; private set; }
        public Guid CategoryId { get; private set; }        
        public Category Category { get; private set; }
        private Product()
        {
        }

        public Product(
            string name,
            string description,
            string brand,
            string model,
            decimal price,
            int stock,
            Guid categoryId,
            string? imageUrl1,
            string? imageUrl2,
            string? imageUrl3)
        {
            Id = Guid.NewGuid();

            Name = name;
            Description = description;
            Brand = brand;
            Model = model;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            ImageUrl1 = imageUrl1;
            ImageUrl2 = imageUrl2;
            ImageUrl3 = imageUrl3;

            CreatedAt = DateTime.UtcNow;
        }
        public void Update(
            string name,
            string description,
            string brand,
            string model,
            decimal price,
            int stock,
            Guid categoryId,
            string? imageUrl1,
            string? imageUrl2,
            string? imageUrl3)
        {
            Name = name;
            Description = description;
            Brand = brand;
            Model = model;
            Price = price;
            Stock = stock;
            CategoryId = categoryId;
            ImageUrl1 = imageUrl1;
            ImageUrl2 = imageUrl2;
            ImageUrl3 = imageUrl3;

            UpdatedAt = DateTime.UtcNow;
        }
        public void IncreaseStock(int quantity)
        {
            Stock += quantity;

            UpdatedAt = DateTime.UtcNow;
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity > Stock)
                throw new InvalidOperationException("Insufficient stock.");

            Stock -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
