using Microsoft.AspNetCore.Mvc;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace LogisticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "User"),
                new Claim("UserId", user.Id.ToString())
            };

            // Kiểm tra xem Key có tồn tại trong appsettings.json không, nếu không dùng key mặc định
            var keyStr = _configuration["Jwt:Key"] ?? "Default_Secret_Key_For_Logistics_2026_Longer_Better";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous] // Quan trọng: Để React có thể gọi mà không cần Token
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return BadRequest("Tên đăng nhập đã tồn tại!");

            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FullName = dto.FullName,
                Phone = dto.Phone,
                RoleId = dto.RoleId == 0 ? 2 : dto.RoleId
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userWithRole = await _context.Users.Include(u => u.Role).FirstAsync(u => u.Id == user.Id);
            var token = CreateToken(userWithRole);

            return Ok(new { Message = "Đăng ký thành công", Token = token, Username = user.Username });
        }

        [AllowAnonymous] // Quan trọng: Cho phép truy cập trang Login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users.Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Username == dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return Unauthorized(new { Message = "Sai tài khoản hoặc mật khẩu" });

            var token = CreateToken(user);

            return Ok(new
            {
                Token = token,
                Username = user.Username,
                Role = user.Role?.Name
            });
        }
    }
}