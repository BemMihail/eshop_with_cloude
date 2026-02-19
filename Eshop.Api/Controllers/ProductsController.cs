using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Eshop.Repository;
using Eshop.Repository.Models;
using Eshop.Api.Model;
using Microsoft.Extensions.Logging;

// Здесь всё хорошо!
// Как развитие можно рассмотреть:
// 1. Не прямое обращение к контексту БД (EshopDbContext), а через репозиторий, т.к. обычно контекст доходить до api не должен
// 1.1. Создать ProductRepository
// 1.2. Создать Business-слой
// 1.3. Обращаться за данными из сервиса бизнес-слоя
// 2. Вместо прямого создания ProductDto в Select инкапсулировать логику
//      (у нас для этого используется AutoMapper, но также будет полезно знать, как это делается через Методы расширения)
// 3. Также хорошо бы использовать Xml-документацию (она добавляет всплывающие подсказки, обычно добавляется ко всему публичному)
//      хотя бы в контроллере (и его методах).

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
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
            [FromQuery] string? search = null,
            [FromQuery] ProductCategory? category = null,
            [FromQuery] bool? inStock = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            const string step = "STEP-1";
            _logger.LogInformation("{step}|{controller}|Запрос всех продуктов с фильтрами: search={search}, category={category}, inStock={inStock}, minPrice={minPrice}, maxPrice={maxPrice}", 
                step, nameof(ProductsController), search, category, inStock, minPrice, maxPrice);
            try { 
                var query = _context.Products.AsQueryable();

                // Фильтр по поиску (вхождение строки в название)
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));
                }

                // Фильтр по категории
                if (category.HasValue)
                {
                    query = query.Where(p => p.Category == category.Value);
                }

                // Фильтр по наличию
                if (inStock.HasValue && inStock.Value)
                {
                    query = query.Where(p => p.Quantity > 0);
                }

                // Фильтр по диапазону цен
                if (minPrice.HasValue)
                {
                    query = query.Where(p => p.Price >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    query = query.Where(p => p.Price <= maxPrice.Value);
                }

                var products = await query
                    .OrderBy(p => p.Name)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Quantity = p.Quantity,
                        ImageUrl = p.ImageUrl,
                        Category = p.Category,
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

        /// <summary>
        ///     Только товары в наличии
        /// </summary>
        /// <returns>Товары</returns>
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
                        Category = p.Category,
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
                        Category = p.Category,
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