using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Eshop.Api.Model
{
    /// <summary>
    /// DTO для создания нового заказа (из корзины или напрямую).
    /// </summary>
    public class OrderCreateDto
    {
        public Guid UserId { get; set; }
        public List<OrderItemCreateDto> Items { get; set; } = new();
    }
}