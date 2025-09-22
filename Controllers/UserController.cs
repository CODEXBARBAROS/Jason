using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JwtAuthenticationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Bu controller JWT doğrulaması gerektirir
    public class UserController : ControllerBase
    {
        [HttpGet("profile")]
        public ActionResult GetProfile()
        {
            // JWT token'dan kullanıcı bilgilerini al
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            return Ok(new
            {
                UserId = userId,
                Email = userEmail,
                Message = "Bu endpoint JWT koruması altındadır."
            });
        }

        [HttpGet("test")]
        public ActionResult TestEndpoint()
        {
            return Ok(new
            {
                Message = "JWT doğrulaması başarılı!",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}
