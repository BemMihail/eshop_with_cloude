using Eshop.Api.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Eshop.Api.Model
{
    public class CartDto
    {
        public Guid CartId { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal TotalPrice => Items.Sum(i => i.Total);
    }
}