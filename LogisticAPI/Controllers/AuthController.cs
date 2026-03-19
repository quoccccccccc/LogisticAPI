using Microsoft.AspNetCore.Mvc;
using LogisticsAPI.Data;
using LogisticsAPI.DTOs;
using System.Linq;

namespace LogisticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Username == dto.Username && x.Password == dto.Password);

            if (user == null)
                return Unauthorized("Sai tài khoản");

            return Ok(user);
        }
    }
}