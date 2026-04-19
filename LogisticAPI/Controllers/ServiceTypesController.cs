using LogisticsAPI.Data;
using LogisticsAPI.DTOs;
using LogisticsAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceTypesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ServiceTypesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LẤY DANH SÁCH (Public)
        [HttpGet]
        public async Task<IActionResult> GetServiceTypes()
        {
            var services = await _context.ServiceTypes
                .Select(s => new ServiceTypeDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    EstimatedHours = s.EstimatedHours
                })
                .ToListAsync();

            return Ok(services);
        }

        // 2. TẠO MỚI (Dùng DTO để Payload sạch)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(ServiceTypeDto dto) // Đổi từ ServiceType thành ServiceTypeDto
        {
            var service = new ServiceType
            {
                Name = dto.Name,
                Description = dto.Description,
                EstimatedHours = dto.EstimatedHours
            };

            _context.ServiceTypes.Add(service);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm loại dịch vụ thành công", id = service.Id });
        }

        // 3. CẬP NHẬT (Dùng DTO)
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ServiceTypeDto dto)
        {
            var service = await _context.ServiceTypes.FindAsync(id);
            if (service == null) return NotFound(new { message = "Không tìm thấy dịch vụ" });

            service.Name = dto.Name;
            service.Description = dto.Description;
            service.EstimatedHours = dto.EstimatedHours;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cập nhật thành công" });
        }

        // 4. XÓA (Chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.ServiceTypes.FindAsync(id);
            if (service == null) return NotFound();

            // Kiểm tra xem có bảng giá nào đang dùng dịch vụ này không
            bool hasRates = await _context.ShippingRates.AnyAsync(r => r.ServiceTypeId == id);
            if (hasRates)
                return BadRequest(new { message = "Không thể xóa vì đã có bảng giá cấu hình cho dịch vụ này." });

            _context.ServiceTypes.Remove(service);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa loại dịch vụ" });
        }
    }
}