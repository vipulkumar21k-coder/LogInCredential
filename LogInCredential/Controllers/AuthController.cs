using LogInCredential.Data;
using LogInCredential.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;

        public AuthController(IConfiguration config, AppDbContext db)
        {
            _config = config;
            _db = db;
        }

        // 🔐 LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            if (login.Username != "test" || login.Password != "1234")
                return Unauthorized("Invalid credentials");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiryMinutes = int.Parse(_config["JwtSettings:ExpiryMinutes"]);
            var expiry = DateTime.UtcNow.AddMinutes(expiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                expires: expiry,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // ✅ SAVE TOKEN IN DB
            _db.TokenBlacklist.Add(new TokenBlacklist
            {
                Token = tokenString,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiry
            });

            await _db.SaveChangesAsync();

            return Ok(new
            {
                token = tokenString,
                expires = expiry
            });
        }

        // 🚪 LOGOUT
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromHeader(Name = "Authorization")] string authHeader)
        {
            string token = authHeader.Replace("Bearer ", "");

            var storedToken = _db.TokenBlacklist
                .FirstOrDefault(x => x.Token == token);

            if (storedToken != null)
            {
                _db.TokenBlacklist.Remove(storedToken);
                await _db.SaveChangesAsync();
            }

            return Ok("Logged out successfully");
        }
    }
}
