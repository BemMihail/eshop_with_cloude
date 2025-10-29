using Eshop.Api.Model;
using Eshop.Repository;
using Eshop.Repository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Eshop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly EshopDbContext _context;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthController> _logger;
        public AuthController(EshopDbContext context, IConfiguration config, ILogger<AuthController> logger)
        {
            _context = context;
            _config = config;
            _logger = logger;
        }

        /// <summary>
        /// Регистрация нового пользователя
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            const string step = "STEP-1";
            _logger.LogInformation("{step}|{controller}|Запрос регистрации пользователя: Email={email}, Username={username}",
                step, nameof(AuthController), dto.Email, dto.Username);
            try { 
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                {
                    _logger.LogWarning("{step}|{controller}|Пользователь с Email={email} уже существует",
                        step, nameof(AuthController), dto.Email);
                    return BadRequest("User already exists.");
                }

                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = string.IsNullOrEmpty(dto.Role) ? "User" : dto.Role
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                _logger.LogInformation("{step}|{controller}|Пользователь успешно зарегистрирован: ID={userId}, Email={email}",
                    step, nameof(AuthController), user.Id, user.Email, user.Role);

                return Ok(new { message = "User registered successfully.", userId = user.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при регистрации пользователя: Email={email}",
                    step, nameof(AuthController), dto.Email);
                return StatusCode(500, "Ошибка при регистрации пользователя");
            }
        }

        /// <summary>
        /// Авторизация пользователя и выдача JWT токена
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto )
        {
            const string step = "STEP-2";
            _logger.LogInformation("{step}|{controller}|Запрос входа пользователя: Email={email}",
                step, nameof(AuthController), dto.Email);
            try { 
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
                if (user == null)
                {
                    _logger.LogWarning("{step}|{controller}|Пользователь с Email={email} не найден",
                        step, nameof(AuthController), dto.Email);
                    return Unauthorized("Invalid credentials.");
                }

                if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    _logger.LogWarning("{step}|{controller}|Неверный пароль для пользователя: Email={email}",
                        step, nameof(AuthController), dto.Email);
                    return Unauthorized("Invalid credentials.");
                }

                var jwtSettings = _config.GetSection("Jwt");
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtSettings["Issuer"],
                    audience: jwtSettings["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(Convert.ToDouble(jwtSettings["ExpiresInMinutes"])),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
                _logger.LogInformation("{step}|{controller}|Успешный вход пользователя: ID={userId}, Email={email}",
                    step, nameof(AuthController), user.Id, user.Email, user.Role);

                return Ok(new
                {
                    token = tokenString,
                    username = user.Username,
                    role = user.Role
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{step}|{controller}|Ошибка при входе пользователя: Email={email}",
                    step, nameof(AuthController), dto.Email);
                return StatusCode(500, "Ошибка при входе в систему");
            }
        }
    }
}