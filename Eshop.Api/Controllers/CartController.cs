using Eshop.Api.Model;
using Eshop.Repository;
using Eshop.Repository.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace Eshop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // доступ только авторизованным
    public class CartController : ControllerBase
    {
        private readonly EshopDbContext _context;
        private readonly ILogger<CartController> _logger;
        public CartController(EshopDbContext context, ILogger<CartController> logger)
        {
            _context = context;
            _logger = logger;
        }

        //Получить корзину текущего пользователя
        [HttpGet]
        public async Task<ActionResult<CartDto>> GetCart()
        {
            const string step = "STEP-1";
            try
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                _logger.LogInformation("{step}|{controller}|Запрос корзины пользователя ID={userId}",
                    step, nameof(CartController), userId);

                var cart = await _context.Carts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                {
                    _logger.LogInformation("{step}|{controller}|Корзина для пользователя ID={userId} не найдена, возвращена пустая корзина",
                        step, nameof(CartController), userId);
                    return Ok(new CartDto { Items = new List<CartItemDto>() });
                }

                var cartDto = new CartDto
                {
                    CartId = cart.Id,
                    Items = cart.Items.Select(i => new CartItemDto
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        Price = i.Product.Price,
                        Quantity = i.Quantity
                    }).ToList()
                };

                _logger.LogInformation("{step}|{controller}|Корзина пользователя ID={userId} получена: {count} товаров",
                    step, nameof(CartController), userId, cartDto.Items.Count);

                return Ok(cartDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении корзины",
                    step, nameof(CartController));
                return StatusCode(500, "Ошибка при получении корзины");
            }
        }

        //Добавить товар в корзину
        [HttpPost("add/{productId}")]
        public async Task<IActionResult> AddToCart(Guid productId, [FromQuery] int quantity = 1)
        {
            const string step = "STEP-2";
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            try
            {
                _logger.LogInformation("{step}|{controller}|Добавление товара в корзину: UserId={userId}, ProductId={productId}",
                    step, nameof(CartController), userId, productId);

                if (quantity <= 0)
                {
                    _logger.LogWarning("{step}|{controller}|Некорректное количество товара: {quantity}",
                        step, nameof(CartController), quantity);
                    return BadRequest("Количество товара должно быть больше 0");
                }

                var user = await _context.Users
                    .Include(u => u.Cart)
                    .ThenInclude(c => c.Items)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    _logger.LogWarning("{step}|{controller}|Пользователь ID={userId} не найден",
                        step, nameof(CartController), userId);
                    return Unauthorized();
                }

                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    _logger.LogWarning("{step}|{controller}|Товар ID={productId} не найден",
                        step, nameof(CartController), productId);
                    return NotFound("Product not found");
                }

                if (product.Quantity < quantity)
                {
                    _logger.LogWarning("{step}|{controller}|Недостаточно товара в наличии: ProductId={productId}, Запрошено={requested}, В наличии={available}",
                        step, nameof(CartController), productId, quantity, product.Quantity);
                    return BadRequest($"Недостаточно товара в наличии. Доступно: {product.Quantity}");
                }

                // Если корзины нет — создаём
                if (user.Cart == null)
                {
                    user.Cart = new Cart
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id
                    };
                    _context.Carts.Add(user.Cart);
                    await _context.SaveChangesAsync(); // Сохраняем корзину сначала
                    _logger.LogInformation("{step}|{controller}|Создана новая корзина для пользователя ID={userId}, CartId={cartId}",
                        step, nameof(CartController), userId, user.Cart.Id);
                }

                var existingItem = user.Cart.Items.FirstOrDefault(i => i.ProductId == productId);
                if (existingItem != null)
                {
                    // Проверяем, не превысит ли новое количество доступный запас
                    var newTotalQuantity = existingItem.Quantity + quantity;
                    if (product.Quantity < newTotalQuantity)
                    {
                        _logger.LogWarning("{step}|{controller}|Превышение доступного количества при добавлении: ProductId={productId}, Текущее в корзине={current}, Добавляемое={adding}, Всего={total}, В наличии={available}",
                            step, nameof(CartController), productId, existingItem.Quantity, quantity, newTotalQuantity, product.Quantity);
                        return BadRequest($"Недостаточно товара в наличии. В корзине уже {existingItem.Quantity} шт., доступно еще {product.Quantity - existingItem.Quantity} шт.");
                    }
                    existingItem.Quantity += quantity;
                    _logger.LogInformation("{step}|{controller}|Увеличено количество товара ProductId={productId} в корзине. Было: {oldQuantity}, Стало: {newQuantity}",
                        step, nameof(CartController), productId, existingItem.Quantity - quantity, existingItem.Quantity);
                }
                else
                {
                    // ВАЖНО: Добавляем через контекст, а не в коллекцию
                    var newCartItem = new CartItem
                    {
                        Id = Guid.NewGuid(),
                        CartId = user.Cart.Id,
                        ProductId = productId,
                        Quantity = quantity
                    };
                    _context.CartItems.Add(newCartItem); // ← ИСПРАВЛЕНИЕ ЗДЕСЬ
                    _logger.LogInformation("{step}|{controller}|Добавлен новый товар ProductId={productId} в корзину CartId={cartId}",
                        step, nameof(CartController), productId, user.Cart.Id);
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("{step}|{controller}|Товар успешно добавлен в корзину: UserId={userId}, ProductId={productId}",
                    step, nameof(CartController), userId, productId);

                return Ok(new { message = "Product added to cart", quantity = quantity });
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "{step}|{controller}|Ошибка базы данных при добавлении товара в корзину: UserId={userId}, ProductId={productId}, Quantity={quantity}. Message: {message}",
                    step, nameof(CartController), userId, productId, quantity, dbEx.Message);

                if (dbEx.InnerException != null)
                {
                    _logger.LogError("Inner Exception: {innerMessage}", dbEx.InnerException.Message);
                }

                return StatusCode(500, "Ошибка базы данных при добавлении товара в корзину");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Неожиданная ошибка при добавлении товара в корзину: UserId={userId}, ProductId={productId}, Quantity={quantity}",
                    step, nameof(CartController), userId, productId, quantity);
                return StatusCode(500, "Ошибка при добавлении товара в корзину");
            }
        }

        //Удалить товар из корзины
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> RemoveFromCart(Guid productId)
        {
            const string step = "STEP-3";
            try {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                _logger.LogInformation("{step}|{controller}|Удаление товара из корзины: UserId={userId}, ProductId={productId}",
                    step, nameof(CartController), userId, productId);
                

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                {
                    _logger.LogWarning("{step}|{controller}|Корзина пользователя ID={userId} не найдена",
                        step, nameof(CartController), userId);
                    return NotFound("Cart not found");
                }

                var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item == null)
                {
                    _logger.LogWarning("{step}|{controller}|Товар ID={productId} не найден в корзине пользователя ID={userId}",
                        step, nameof(CartController), productId, userId);
                    return NotFound("Item not found in cart");
                }

                cart.Items.Remove(item);
            await _context.SaveChangesAsync();

                _logger.LogInformation("{step}|{controller}|Товар успешно удален из корзины: UserId={userId}, ProductId={productId}",
                        step, nameof(CartController), userId, productId);

                return Ok("Item removed from cart");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при удалении товара из корзины: UserId={userId}, ProductId={productId}",
                    step, nameof(CartController), User.FindFirstValue(ClaimTypes.NameIdentifier), productId);
                return StatusCode(500, "Ошибка при удалении товара из корзины");
            }
        }
    }
}