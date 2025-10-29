using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Eshop.Repository;
using Eshop.Api.Model;
using Microsoft.Extensions.Logging;

namespace Eshop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly EshopDbContext _context;
        private readonly ILogger<ProductsController> _logger;
        public ProductsController(EshopDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            const string step = "STEP-1";
            _logger.LogInformation("{step}|{controller}|Запрос всех продуктов", step, nameof(ProductsController));
            try { 
                var products = await _context.Products
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation("{step}|{controller}|Получено {count} продуктов", step, nameof(ProductsController), products.Count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении списка продуктов", step, nameof(ProductsController));
                return StatusCode(500, "Ошибка при получении списка продуктов");
            }
        }

        // GET: api/products/available (только товары в наличии)
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAvailableProducts()
        {
            const string step = "STEP-2";
            _logger.LogInformation("{step}|{controller}|Запрос продуктов в наличии", step, nameof(ProductsController));
            try { 
                var products = await _context.Products
                    .Where(p => p.Quantity > 0)
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation("{step}|{controller}|Найдено {count} продуктов в наличии", step, nameof(ProductsController), products.Count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении доступных продуктов", step, nameof(ProductsController));
                return StatusCode(500, "Ошибка при получении доступных продуктов");
            }
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
        {
            const string step = "STEP-3";
            _logger.LogInformation("{step}|{controller}|Запрос продукта по ID={id}", step, nameof(ProductsController), id);
            try {
                var product = await _context.Products
                    .Where(p => p.Id == id)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (product == null)
                {
                    _logger.LogWarning("{step}|{controller}|Продукт с ID={id} не найден", step, nameof(ProductsController), id);
                    return NotFound();
                }

                _logger.LogInformation("{step}|{controller}|Продукт с ID={id} найден: {name}", step, nameof(ProductsController), id, product.Name);
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении продукта ID={id}", step, nameof(ProductsController), id);
                return StatusCode(500, "Ошибка при получении продукта");
            }
        }
    }
}