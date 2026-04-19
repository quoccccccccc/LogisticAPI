using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;

namespace LogisticsAPI.Controllers
{
    [Authorize] // Phải có Token mới vào được đây
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // Helper lấy UserId từ Token để đảm bảo người dùng chỉ xem được thông báo của chính mình
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return string.IsNullOrEmpty(userIdClaim) ? 0 : int.Parse(userIdClaim);
        }

        // 1. GET: api/Notifications
        // Lấy danh sách thông báo của người đang đăng nhập
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications()
        {
            int userId = GetCurrentUserId();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    OrderId = n.OrderId
                })
                .ToListAsync();

            return Ok(notifications);
        }

        // 2. PATCH: api/Notifications/{id}/read
        // Đánh dấu thông báo là đã đọc
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            int userId = GetCurrentUserId();
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (notification == null)
                return NotFound(new { message = "Thông báo không tồn tại hoặc không thuộc về bạn." });

            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã đánh dấu đã đọc thành công." });
        }

        // 3. POST: api/Notifications
        // Admin hoặc Staff gửi thông báo cho User (Dùng DTO để Payload không bị lặp)
        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<IActionResult> PostNotification(NotificationCreateDto dto)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                Title = dto.Title,
                Message = dto.Message,
                OrderId = dto.OrderId,
                IsRead = false, // Mặc định là chưa đọc
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Gửi thông báo thành công", id = notification.Id });
        }

        // 4. DELETE: api/Notifications/{id}
        // Người dùng xóa thông báo của chính mình
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            int userId = GetCurrentUserId();
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (notification == null) return NotFound();

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xóa thông báo." });
        }
    }
}