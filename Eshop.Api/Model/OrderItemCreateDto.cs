using System.ComponentModel.DataAnnotations;

namespace Eshop.Api.Model
{
    public class OrderItemCreateDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
