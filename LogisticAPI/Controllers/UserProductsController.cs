using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace LogisticAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserProductsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET: Lấy danh sách (Đã thêm ImageUrl)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserProductDto>>> GetUserProducts()
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);

            return await _context.UserProducts
                .Where(p => p.UserId == userId)
                .Select(p => new UserProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    ImageUrl = p.ImageUrl, // Trả về link ảnh
                    Weight = p.Weight,
                    Length = p.Length,
                    Width = p.Width,
                    Height = p.Height,
                    DefaultValue = p.DefaultValue,
                    UserId = p.UserId
                }).ToListAsync();
        }

        // 2. GET BY ID: (Đã thêm ImageUrl)
        [HttpGet("{id}")]
        public async Task<ActionResult<UserProductDto>> GetUserProduct(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);

            var p = await _context.UserProducts
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (p == null) return NotFound("Không tìm thấy hàng hóa này");

            return new UserProductDto
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.ImageUrl, // Trả về link ảnh
                Weight = p.Weight,
                Length = p.Length,
                Width = p.Width,
                Height = p.Height,
                DefaultValue = p.DefaultValue,
                UserId = p.UserId
            };
        }

        // 3. POST: Thêm mới (Đã map ImageUrl)
        [HttpPost]
        public async Task<ActionResult<UserProductDto>> PostUserProduct(UserProductDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);

            var userProduct = new UserProduct
            {
                Name = dto.Name,
                ImageUrl = dto.ImageUrl, // Lưu link ảnh từ DTO gửi lên
                Weight = dto.Weight,
                Length = dto.Length,
                Width = dto.Width,
                Height = dto.Height,
                DefaultValue = dto.DefaultValue,
                UserId = userId
            };

            _context.UserProducts.Add(userProduct);
            await _context.SaveChangesAsync();

            dto.Id = userProduct.Id;
            dto.UserId = userId;

            return CreatedAtAction("GetUserProduct", new { id = userProduct.Id }, dto);
        }

        // 4. PUT: Sửa (Đã thêm ImageUrl)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUserProduct(int id, UserProductDto dto)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);
            var userProduct = await _context.UserProducts
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (userProduct == null) return NotFound("Bạn không có quyền sửa hàng này");

            userProduct.Name = dto.Name;
            userProduct.ImageUrl = dto.ImageUrl; // Cập nhật link ảnh mới
            userProduct.Weight = dto.Weight;
            userProduct.Length = dto.Length;
            userProduct.Width = dto.Width;
            userProduct.Height = dto.Height;
            userProduct.DefaultValue = dto.DefaultValue;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserProductExists(id)) return NotFound();
                else throw;
            }

            return Ok("Cập nhật thành công");
        }

        // 5. DELETE: Xóa (Giữ nguyên)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserProduct(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId")?.Value);
            var userProduct = await _context.UserProducts
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (userProduct == null) return NotFound("Hàng không tồn tại hoặc không phải của bạn");

            _context.UserProducts.Remove(userProduct);
            await _context.SaveChangesAsync();

            return Ok("Xóa thành công");
        }

        private bool UserProductExists(int id)
        {
            return _context.UserProducts.Any(e => e.Id == id);
        }
    }
}