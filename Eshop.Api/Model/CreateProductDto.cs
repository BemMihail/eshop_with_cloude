using System.ComponentModel.DataAnnotations;
using Eshop.Repository.Models;

namespace Eshop.Api.Model
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public string? ImageUrl { get; set; }

        [Required]
        public ProductCategory Category { get; set; }
    }
}