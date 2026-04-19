using Microsoft.AspNetCore.Mvc;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // Cần thiết để dùng Authorize

namespace LogisticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")] // Chặn toàn bộ Controller, chỉ Admin mới được vào
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LẤY TẤT CẢ (Chỉ Admin)
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _context.Users
                .Include(u => u.Role)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    AvatarUrl = u.AvatarUrl,
                    RoleName = u.Role.Name
                })
                .ToList();

            return Ok(users);
        }


        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("Không có file");

            // Tạo thư mục nếu chưa có
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            // Tạo tên file duy nhất để không bị trùng
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Trả về link ảnh (ví dụ: https://localhost:7000/uploads/ten-file.jpg)
            var url = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";
            return Ok(new { url });
        }

        // 2. LẤY THEO ID (Chỉ Admin)
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    AvatarUrl = u.AvatarUrl,
                    RoleName = u.Role.Name
                })
                .FirstOrDefault();

            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng" });
            return Ok(user);
        }

        // 3. TẠO NGƯỜI DÙNG (Chỉ Admin)
        [HttpPost]
        public IActionResult Create(RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại" });

            if (_context.Users.Any(u => u.Phone == dto.Phone))
                return BadRequest(new { message = "Số điện thoại đã được sử dụng" });

            if (!_context.Roles.Any(r => r.Id == dto.RoleId))
                return BadRequest(new { message = "Quyền (RoleId) không tồn tại" });

            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                FullName = dto.FullName,
                Phone = dto.Phone,
                AvatarUrl = dto.AvatarUrl,
                RoleId = dto.RoleId
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "Tạo người dùng thành công" });
        }

        // 4. CẬP NHẬT (Chỉ Admin)
        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateUserDto dto)
        {
            var user = _context.Users.Find(id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy người dùng" });

            if (_context.Users.Any(u => u.Username == dto.Username && u.Id != id))
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại" });

            if (_context.Users.Any(u => u.Phone == dto.Phone && u.Id != id))
                return BadRequest(new { message = "Số điện thoại này đã thuộc về người khác" });

            if (!_context.Roles.Any(r => r.Id == dto.RoleId))
                return BadRequest(new { message = "Role không tồn tại" });

            user.Username = dto.Username;
            user.FullName = dto.FullName;
            user.Phone = dto.Phone;
            user.AvatarUrl = dto.AvatarUrl;
            user.RoleId = dto.RoleId;

            // chỉ đổi password khi có nhập
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            _context.SaveChanges();

            return Ok(new { message = "Cập nhật thành công" });
        }

        // 5. XÓA (Chỉ Admin)
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy người dùng" });

            // Lưu ý: Kiểm tra xem user này có đang có đơn hàng hay địa chỉ nào không trước khi xóa
            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok(new { message = "Xóa thành công" });
        }
    }
}