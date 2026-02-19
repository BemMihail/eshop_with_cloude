using Eshop.Api.Model;
using ExcelDataReader;
using Eshop.Repository;
using Eshop.Repository.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ClosedXML.Excel;
using System.IO;

namespace Eshop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Только для администраторов
    public class AdminController : ControllerBase
    {
        private readonly EshopDbContext _context;
        private readonly ILogger<AdminController> _logger;
        private const string ExcelFolder = @"D:\VS_Code_project\SkyAliance\Товары"; // Папка с Excel-файлами
        private static readonly string ProcessedFilesLog = Path.Combine(ExcelFolder, "processed_files.log"); // Лог уже обработанных файлов


        public AdminController(EshopDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Импорт товаров из Excel-файлов
        /// </summary>
        [HttpPost("import-products")]
        public async Task<IActionResult> ImportProductsFromExcel()
        {
            const string step = "STEP-ADMIN-IMPORT-EXCEL";
            _logger.LogInformation("{step}|{controller}|Старт импорта товаров из Excel", step, nameof(AdminController));

            try
            {
                // ✅ Кодировка для ExcelDataReader
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                // ✅ Проверяем папку с Excel-файлами
                if (!Directory.Exists(ExcelFolder))
                {
                    _logger.LogWarning("{step}|{controller}|Папка с Excel файлами не найдена: {folder}", step, nameof(AdminController), ExcelFolder);
                    return BadRequest("Папка с Excel файлами не найдена.");
                }

                // ✅ Проверяем папку и лог-файл для обработанных файлов
                var processedDir = Path.GetDirectoryName(ProcessedFilesLog);
                if (!Directory.Exists(processedDir))
                {
                    Directory.CreateDirectory(processedDir!);
                    _logger.LogInformation("{step}|{controller}|Создана папка для логов: {dir}", step, nameof(AdminController), processedDir);
                }

                if (!System.IO.File.Exists(ProcessedFilesLog))
                {
                    System.IO.File.WriteAllText(ProcessedFilesLog, string.Empty);
                    _logger.LogInformation("{step}|{controller}|Создан лог-файл: {path}", step, nameof(AdminController), ProcessedFilesLog);
                }

                // ✅ Загружаем список уже обработанных файлов
                var processedFiles = new HashSet<string>(
                    System.IO.File.ReadAllLines(ProcessedFilesLog)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                     .Select(Path.GetFileName)
                );

                // ✅ Находим новые файлы
                var excelFiles = Directory.GetFiles(ExcelFolder, "*.xlsx")
                    .Where(f => !processedFiles.Contains(Path.GetFileName(f)))
                    .ToList();

                if (!excelFiles.Any())
                {
                    _logger.LogInformation("{step}|{controller}|Нет новых файлов для обработки", step, nameof(AdminController));
                    return Ok("Нет новых файлов для обработки.");
                }

                foreach (var file in excelFiles)
                {
                    _logger.LogInformation("{step}|{controller}|Обработка файла: {file}", step, nameof(AdminController), file);

                    using var stream = System.IO.File.Open(file, FileMode.Open, FileAccess.Read);
                    using var reader = ExcelReaderFactory.CreateReader(stream);

                    var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    });

                    var table = dataSet.Tables[0]; // Берём первый лист Excel

                    foreach (DataRow row in table.Rows)
                    {
                        var name = row["Название товара"]?.ToString()?.Trim();
                        var description = row["Описание товара"]?.ToString()?.Trim();
                        var priceStr = row["Цена"]?.ToString()?.Trim();
                        var quantityStr = row["Количество"]?.ToString()?.Trim();
                        var categoryStr = row["Категория"]?.ToString()?.Trim();

                        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(priceStr) || string.IsNullOrEmpty(quantityStr))
                        {
                            _logger.LogWarning("{step}|{controller}|Пропущена строка из-за пустых данных: {row}", step, nameof(AdminController), string.Join(", ", row.ItemArray));
                            continue;
                        }

                        if (!decimal.TryParse(priceStr, out var price) || !int.TryParse(quantityStr, out var quantity))
                        {
                            _logger.LogWarning("{step}|{controller}|Некорректные данные в строке: {row}", step, nameof(AdminController), string.Join(", ", row.ItemArray));
                            continue;
                        }

                        // Парсинг категории (по умолчанию Home)
                        var category = ProductCategory.Home;
                        if (!string.IsNullOrEmpty(categoryStr))
                        {
                            if (!Enum.TryParse<ProductCategory>(categoryStr, true, out category))
                            {
                                _logger.LogWarning("{step}|{controller}|Неизвестная категория '{cat}', используется Home", step, nameof(AdminController), categoryStr);
                                category = ProductCategory.Home;
                            }
                        }

                        var normalizedName = name.ToLowerInvariant();

                        
                        var existingProduct = _context.Products.Local
                            .FirstOrDefault(p => p.Name.ToLower() == normalizedName);

                        
                        existingProduct ??= await _context.Products
                            .FirstOrDefaultAsync(p => p.Name.ToLower() == normalizedName);

                        if (existingProduct != null)
                        {
                            existingProduct.Quantity += quantity;
                            existingProduct.Price = price;
                            existingProduct.Description = description;
                            existingProduct.Category = category;
                            _logger.LogInformation("{step}|{controller}|Обновлён товар: {name}, +{qty}", step, nameof(AdminController), name, quantity);
                        }
                        else
                        {
                            var product = new Product
                            {
                                Name = name,
                                Description = description,
                                Price = price,
                                Quantity = quantity,
                                Category = category,
                                CreatedAt = DateTime.UtcNow
                            };
                            _context.Products.Add(product);
                            _logger.LogInformation("{step}|{controller}|Добавлен новый товар: {name}", step, nameof(AdminController), name);
                        }
                    }

                    await _context.SaveChangesAsync();

                    // Отмечаем файл как обработанный
                    await System.IO.File.AppendAllTextAsync(ProcessedFilesLog, Path.GetFileName(file) + Environment.NewLine);
                    _logger.LogInformation("{step}|{controller}|Файл успешно обработан и добавлен в лог: {file}", step, nameof(AdminController), file);
                }

                return Ok("Импорт товаров из Excel завершён успешно.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при импорте товаров из Excel: {msg}", step, nameof(AdminController), ex.Message);
                return StatusCode(500, $"Ошибка при импорте товаров: {ex.Message}");
            }
        }

        [HttpGet("export-products")]
        public async Task<IActionResult> ExportProductsToExcel()
        {
            const string step = "STEP-ADMIN-EXPORT-EXCEL";
            try
            {
                _logger.LogInformation("{step}|{controller}|Старт экспорта товаров в Excel", step, nameof(AdminController));

                var products = await _context.Products
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                if (!products.Any())
                    return NotFound("Нет товаров для экспорта");

                var workbook = new ClosedXML.Excel.XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Products");

                worksheet.Cell(1, 1).Value = "Название товара";
                worksheet.Cell(1, 2).Value = "Описание товара";
                worksheet.Cell(1, 3).Value = "Цена";
                worksheet.Cell(1, 4).Value = "Количество";
                worksheet.Cell(1, 5).Value = "Категория";
                worksheet.Cell(1, 6).Value = "Дата создания";

                for (int i = 0; i < products.Count; i++)
                {
                    var row = i + 2;
                    var p = products[i];
                    worksheet.Cell(row, 1).Value = p.Name;
                    worksheet.Cell(row, 2).Value = p.Description;
                    worksheet.Cell(row, 3).Value = p.Price;
                    worksheet.Cell(row, 4).Value = p.Quantity;
                    worksheet.Cell(row, 5).Value = p.Category.ToString();
                    worksheet.Cell(row, 6).Value = p.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
                }

                // Используем обычный MemoryStream без using
                var stream = new MemoryStream();
                workbook.SaveAs(stream);
                stream.Position = 0; // обязательно сбросить в начало

                return File(stream,
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "Products.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при экспорте товаров: {msg}", step, nameof(AdminController), ex.Message);
                return StatusCode(500, $"Ошибка при экспорте товаров: {ex.Message}");
            }
        }


        /// <summary>
        /// Получить все товары
        /// </summary>
        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
        {
            const string step = "STEP-ADMIN-GET-ALL";
            try
            {
                _logger.LogInformation("{step}|{controller}|Получение списка всех товаров", step, nameof(AdminController));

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
                        Category = p.Category,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync();

                _logger.LogInformation("{step}|{controller}|Найдено {count} товаров", step, nameof(AdminController), products.Count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении списка товаров", step, nameof(AdminController));
                return StatusCode(500, "Ошибка при получении списка товаров");
            }
        }

        /// <summary>
        /// Получить товар по ID
        /// </summary>
        [HttpGet("products/{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(Guid id)
        {
            const string step = "STEP-ADMIN-GET-ONE";
            try
            {
                _logger.LogInformation("{step}|{controller}|Запрос товара ID={id}", step, nameof(AdminController), id);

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
                    _logger.LogWarning("{step}|{controller}|Товар ID={id} не найден", step, nameof(AdminController), id);
                    return NotFound();
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при получении товара ID={id}", step, nameof(AdminController), id);
                return StatusCode(500, "Ошибка при получении товара");
            }
        }

        /// <summary>
        /// Добавить новый товар
        /// </summary>
        [HttpPost("products")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto dto)
        {
            const string step = "STEP-ADMIN-ADD";
            _logger.LogInformation("{step}|{controller}|Попытка добавить товар: Name={name}", step, nameof(AdminController), dto.Name);
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("{step}|{controller}|Невалидная модель при добавлении товара", step, nameof(AdminController));
                    return BadRequest(ModelState);
                }

                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    Quantity = dto.Quantity,
                    ImageUrl = dto.ImageUrl,
                    Category = dto.Category,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("{step}|{controller}|Товар успешно добавлен: ID={id}, Name={name}", step, nameof(AdminController), product.Id, product.Name);
                return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при добавлении товара: Name={name}", step, nameof(AdminController), dto.Name);
                return StatusCode(500, "Ошибка при добавлении товара");
            }
        }

        /// <summary>
        /// Обновить товар
        /// </summary>
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductDto dto)
        {
            const string step = "STEP-ADMIN-UPDATE";
            try
            {
                _logger.LogInformation("{step}|{controller}|Запрос на обновление товара ID={id}", step, nameof(AdminController), id);

                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning("{step}|{controller}|Товар ID={id} не найден", step, nameof(AdminController), id);
                    return NotFound();
                }

                product.Name = dto.Name ?? product.Name;
                product.Description = dto.Description ?? product.Description;
                product.Price = dto.Price ?? product.Price;
                product.Quantity = dto.Quantity ?? product.Quantity;
                product.ImageUrl = dto.ImageUrl ?? product.ImageUrl;
                product.Category = dto.Category ?? product.Category;

                await _context.SaveChangesAsync();
                _logger.LogInformation("{step}|{controller}|Товар успешно обновлен: ID={id}, Name={name}", step, nameof(AdminController), product.Id, product.Name);

                return Ok("Product updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при обновлении товара ID={id}", step, nameof(AdminController), id);
                return StatusCode(500, "Ошибка при обновлении товара");
            }
        }

        /// <summary>
        /// Удалить товар
        /// </summary>
        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            const string step = "STEP-ADMIN-DELETE";
            try
            {
                _logger.LogInformation("{step}|{controller}|Запрос на удаление товара ID={id}", step, nameof(AdminController), id);

                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    _logger.LogWarning("{step}|{controller}|Товар ID={id} не найден", step, nameof(AdminController), id);
                    return NotFound();
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("{step}|{controller}|Товар удален: ID={id}, Name={name}", step, nameof(AdminController), product.Id, product.Name);
                return Ok("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при удалении товара ID={id}", step, nameof(AdminController), id);
                return StatusCode(500, "Ошибка при удалении товара");
            }
        }
    }
}