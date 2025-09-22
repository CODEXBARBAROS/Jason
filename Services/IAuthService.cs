using JwtAuthenticationAPI.Models;

namespace JwtAuthenticationAPI.Services
{
    public interface IAuthService
    {
        string GenerateJwtToken(User user);
        bool VerifyPassword(string password, string hashedPassword);
        string HashPassword(string password);
    }
}
