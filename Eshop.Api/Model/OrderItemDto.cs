using System;

namespace Eshop.Api.Model
{
    /// <summary>
    /// DTO для возврата информации о позиции заказа.
    /// </summary>
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}