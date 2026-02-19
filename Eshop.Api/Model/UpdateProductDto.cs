using Eshop.Repository.Models;

namespace Eshop.Api.Model
{
    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public ProductCategory? Category { get; set; }
    }
}