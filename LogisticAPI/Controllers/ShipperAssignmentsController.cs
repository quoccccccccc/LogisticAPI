using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShipperAssignmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShipperAssignmentsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. ADMIN: Phân công Shipper cho đơn hàng
        [Authorize(Roles = "Admin,Staff")]
        [HttpPost("assign")]
        public async Task<IActionResult> AssignShipper([FromBody] AssignShipperDto dto)
        {
            // Kiểm tra đơn hàng có tồn tại không
            var order = await _context.Orders.FindAsync(dto.OrderId);
            if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng" });

            // Kiểm tra Shipper có tồn tại và đúng Role không
            var shipper = await _context.Users.FindAsync(dto.ShipperId);
            if (shipper == null) return NotFound(new { message = "Không tìm thấy tài xế" });

            // Tạo bản ghi phân công
            var assignment = new ShipperAssignment
            {
                OrderId = dto.OrderId,
                ShipperId = dto.ShipperId,
                AssignedAt = DateTime.UtcNow
            };

            _context.ShipperAssignments.Add(assignment);

            // Cập nhật trạng thái đơn hàng sang "Đang điều phối" hoặc tương đương nếu muốn
            // order.Status = 2; 

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Đã phân công đơn hàng {dto.OrderId} cho tài xế {shipper.FullName}" });
        }

        // 2. SHIPPER: Xem danh sách đơn hàng ĐƯỢC GIAO cho mình
        [HttpGet("my-tasks")]
        public async Task<IActionResult> GetMyTasks()
        {
            // Lấy ShipperId từ Token (UserId mà ông đã lưu trong JWT)
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            int shipperId = int.Parse(userIdClaim);

            var tasks = await _context.ShipperAssignments
                .Include(a => a.Order)
                .Where(a => a.ShipperId == shipperId)
                .Select(a => new {
                    AssignmentId = a.Id,
                    OrderInfo = a.Order,
                    AssignedAt = a.AssignedAt
                })
                .ToListAsync();

            return Ok(tasks);
        }
    }
}