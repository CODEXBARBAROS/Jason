using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JwtAuthenticationAPI.Data;
using JwtAuthenticationAPI.DTOs;
using JwtAuthenticationAPI.Models;
using JwtAuthenticationAPI.Services;

namespace JwtAuthenticationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _authService;

        public AuthController(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<LoginResponseDto>> Register(RegisterRequestDto request)
        {
            // Email'in zaten kayıtlı olup olmadığını kontrol et
            if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            {
                return BadRequest(new { message = "Bu email adresi zaten kayıtlı." });
            }

            // Yeni kullanıcı oluştur
            var user = new User
            {
                Email = request.Email,
                Password = _authService.HashPassword(request.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // JWT token oluştur
            var token = _authService.GenerateJwtToken(user);

            return Ok(new LoginResponseDto
            {
                Token = token,
                Email = user.Email,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
        {
            // Kullanıcıyı email ile bul
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            
            if (user == null)
            {
                return Unauthorized(new { message = "Geçersiz email veya şifre." });
            }

            // Şifreyi doğrula
            if (!_authService.VerifyPassword(request.Password, user.Password))
            {
                return Unauthorized(new { message = "Geçersiz email veya şifre." });
            }

            // JWT token oluştur
            var token = _authService.GenerateJwtToken(user);

            return Ok(new LoginResponseDto
            {
                Token = token,
                Email = user.Email,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });
        }
    }
}
