using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace online_grocery_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _jwtSecret = "your-super-secret-key-that-is-very-long-and-complex-for-jwt-signing";
        private readonly string _jwtIssuer = "OnlineGroceryAPI";
        private readonly string _jwtAudience = "OnlineGroceryClient";

        // Hardcoded users for demo purposes
        private static readonly Dictionary<string, (string Password, string Role)> DemoUsers = new()
        {
            { "admin", ("admin123", "Admin") },
            { "customer", ("customer123", "Customer") }
        };

        [HttpPost("login")]
        public ActionResult<AuthResponse> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Username and password are required." });
            }

            // Validate credentials
            if (!DemoUsers.TryGetValue(request.Username, out var userInfo))
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            if (userInfo.Password != request.Password)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            // Generate JWT token
            var token = GenerateJwtToken(request.Username, userInfo.Role);

            return Ok(new AuthResponse
            {
                Token = token,
                User = new UserInfo
                {
                    Username = request.Username,
                    Role = userInfo.Role
                }
            });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, username),
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = _jwtIssuer,
                Audience = _jwtAudience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class AuthResponse
    {
        public string? Token { get; set; }
        public UserInfo? User { get; set; }
    }

    public class UserInfo
    {
        public string? Username { get; set; }
        public string? Role { get; set; }
    }
}
