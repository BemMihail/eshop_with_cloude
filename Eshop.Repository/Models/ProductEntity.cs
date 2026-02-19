using System;

namespace Eshop.Repository.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public ProductCategory Category { get; set; } = ProductCategory.Home;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}