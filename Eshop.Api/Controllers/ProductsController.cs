using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Eshop.Repository;         
using Eshop.Api.Model;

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

        public ProductsController(EshopDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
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

            return Ok(products);
        }

        /// <summary>
        ///     Только товары в наличии
        /// </summary>
        /// <returns>Товары</returns>
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAvailableProducts()
        {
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

            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
        {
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
                return NotFound();
            }

            return product;
        }
    }
}