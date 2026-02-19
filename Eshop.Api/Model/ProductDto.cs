using System;
using Eshop.Repository.Models;

namespace Eshop.Api.Model
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        // " = string.Empty;" - это хорошо, может помоч избежать проверок на null (и, соответственно NullReferenceException)
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public ProductCategory Category { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}