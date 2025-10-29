using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Eshop.Repository;
using Eshop.Repository.Models;
using Eshop.Api.Model;

namespace Eshop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly EshopDbContext _context;
        private readonly ILogger<OrderController> _logger;

        public OrderController(EshopDbContext context, ILogger<OrderController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Получить список всех заказов (с позициями).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            try
            {
                _logger.LogInformation("Получение списка заказов...");

                var orders = await _context.Orders
                    .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                    .OrderByDescending(o => o.CreatedAt)
                    .Select(o => new OrderDto
                    {
                        Id = o.Id,
                        UserId = o.UserId,
                        CreatedAt = o.CreatedAt,
                        TotalAmount = o.TotalAmount,
                        Items = o.Items.Select(i => new OrderItemDto
                        {
                            Id = i.Id,
                            ProductId = i.ProductId,
                            ProductName = i.Product.Name,
                            UnitPrice = i.UnitPrice,
                            Quantity = i.Quantity
                        }).ToList()
                    })
                    .ToListAsync();

                _logger.LogInformation("Успешно получено {Count} заказов", orders.Count);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении заказов");
                return StatusCode(500, "Ошибка при получении заказов");
            }
        }

        /// <summary>
        /// Создать новый заказ.
        /// </summary>
        [HttpPost("checkout")]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Некорректные данные для создания заказа");
                return BadRequest(ModelState);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Создание заказа для пользователя {UserId}", dto.UserId);

                var productIds = dto.Items.Select(i => i.ProductId).ToList();

                var products = await _context.Products
                    .Where(p => productIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                var orderItems = new List<OrderItem>();
                decimal totalAmount = 0;

                foreach (var itemDto in dto.Items)
                {
                    if (!products.TryGetValue(itemDto.ProductId, out var product))
                    {
                        _logger.LogWarning("Товар {ProductId} не найден", itemDto.ProductId);
                        return NotFound($"Product with ID {itemDto.ProductId} not found");
                    }

                    if (product.Quantity < itemDto.Quantity)
                    {
                        _logger.LogWarning("Недостаточно товара {ProductName} на складе", product.Name);
                        return BadRequest($"Not enough quantity for product: {product.Name}");
                    }

                    product.Quantity -= itemDto.Quantity;

                    var orderItem = new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = product.Id,
                        UnitPrice = product.Price,
                        Quantity = itemDto.Quantity
                    };

                    totalAmount += orderItem.UnitPrice * orderItem.Quantity;
                    orderItems.Add(orderItem);
                }

                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = dto.UserId,
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    Items = orderItems
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Заказ {OrderId} успешно создан", order.Id);

                var result = new OrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    CreatedAt = order.CreatedAt,
                    TotalAmount = order.TotalAmount,
                    Items = order.Items.Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = products[i.ProductId].Name,
                        UnitPrice = i.UnitPrice,
                        Quantity = i.Quantity
                    }).ToList()
                };

                return CreatedAtAction(nameof(GetOrders), new { id = order.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании заказа");
                await transaction.RollbackAsync();
                return StatusCode(500, "Ошибка при создании заказа");
            }
        }
    }
}