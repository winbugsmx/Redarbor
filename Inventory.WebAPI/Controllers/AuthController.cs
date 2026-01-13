using System;
using Microsoft.AspNetCore.Mvc;
using Inventory.WebAPI.Auth;
using Inventory.WebAPI.Controllers.Dtos;

namespace Inventory.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Username and password are required." });
            }
            var secretKey = Environment.GetEnvironmentVariable("JWT__SECRET_KEY") ?? throw new InvalidOperationException("JWT__SECRET_KEY environment variable is required");
            var issuer = Environment.GetEnvironmentVariable("JWT__ISSUER") ?? throw new InvalidOperationException("JWT__ISSUER environment variable is required");
            var audience = Environment.GetEnvironmentVariable("JWT__AUDIENCE") ?? throw new InvalidOperationException("JWT__AUDIENCE environment variable is required");
            var expirationMinutesStr = Environment.GetEnvironmentVariable("JWT__EXPIRATION_MINUTES") ?? "60";
            var expirationMinutes = int.Parse(expirationMinutesStr);
            var jwtService = new JwtService(secretKey, issuer, audience, expirationMinutes);
            var userId = Guid.NewGuid().ToString();
            var token = jwtService.GenerateToken(request.Username, userId);
            return Ok(new LoginResponse
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
            });
        }
    }
}
