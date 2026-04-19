using LogisticsAPI.DTOs;
using LogisticsAPI.Models;
using LogisticsAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using LogisticAPI.Controllers;

namespace LogisticsAPI.Controllers
{
    [Authorize] // Bắt buộc phải có Token mới xài được Order
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 1. Lấy danh sách đơn hàng của CHÍNH TÔI
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirst("UserId")?.Value;
            var orders = await _orderService.GetOrdersByUserIdAsync(userId);
            return Ok(orders);
        }

        // 2. GET: api/Order/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound(new { message = $"Không tìm thấy đơn hàng ID {id}." });
            }

            // Kiểm tra bảo mật cơ bản
            var userId = User.FindFirst("UserId")?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(order);
        }

        // 3. POST: api/Order
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                var result = await _orderService.CreateOrderAsync(dto, userId);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 4. PUT: api/Order/{id}/status
        // FIX: Đã xóa đoạn code thừa gây lỗi Swagger 500
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            try
            {
                // LẤY ID NGƯỜI DÙNG ĐANG ĐĂNG NHẬP TỪ TOKEN
                // Lưu ý: Key "UserId" phải khớp với lúc bạn tạo Token (thường là ClaimTypes.NameIdentifier)
                var currentUserIdStr = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(currentUserIdStr))
                    return Unauthorized(new { message = "Không xác định được danh tính người dùng." });

                int currentUserId = int.Parse(currentUserIdStr);

                // TRUYỀN THÊM currentUserId VÀO HÀM SERVICE
                var success = await _orderService.UpdateOrderStatusAsync(
    id,
    (int)dto.NewStatus, // Ép kiểu từ Enum về int ở đây
    dto.Note,
    dto.Location,
    dto.WarehouseId,
    currentUserId
);
                return Ok(new { message = "Cập nhật trạng thái thành công." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 5. DELETE: api/Order/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var adminName = User.Identity?.Name ?? "Admin";
                await _orderService.DeleteOrderAsync(id, adminName);
                return Ok(new { message = "Đã xóa đơn hàng thành công (Soft Delete)." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet] // Route: api/Order
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}