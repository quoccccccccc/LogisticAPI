using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogisticsAPI.Data;
using LogisticsAPI.Models;
using LogisticsAPI.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace LogisticsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarehousesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WarehousesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách kho (Public)
        [HttpGet]
        public async Task<IActionResult> GetWarehouses()
        {
            var warehouses = await _context.Warehouses
                .Include(w => w.Province)
                .Select(w => new {
                    w.Id,
                    w.Name,
                    w.Address,
                    ProvinceName = w.Province.Name
                })
                .AsNoTracking()
                .ToListAsync();
            return Ok(warehouses);
        }

        // 2. Chi tiết kho (Public)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWarehouse(int id)
        {
            var warehouse = await _context.Warehouses
                .Include(w => w.Province)
                .Where(w => w.Id == id)
                .Select(w => new {
                    w.Id,
                    w.Name,
                    w.Address,
                    ProvinceName = w.Province.Name
                })
                .FirstOrDefaultAsync();

            if (warehouse == null) return NotFound(new { message = "Không tìm thấy kho này." });
            return Ok(warehouse);
        }

        // 3. Đơn hàng tại kho (Cần Auth: Admin hoặc Staff bưu cục)
        [Authorize(Roles = "Admin,Staff")]
        [HttpGet("{id}/current-orders")]
        public async Task<IActionResult> GetOrdersInWarehouse(int id)
        {
            var allLogs = await _context.OrderLogs.AsNoTracking().ToListAsync();

            var orderIdsInWarehouse = allLogs
                .GroupBy(l => l.OrderId)
                .Select(g => g.OrderByDescending(x => x.CreatedAt).First())
                .Where(l => l.WarehouseId == id)
                .Select(l => l.OrderId)
                .Distinct()
                .ToList();

            if (!orderIdsInWarehouse.Any()) return Ok(new List<object>());

            var orders = await _context.Orders
                .Where(o => orderIdsInWarehouse.Contains(o.Id) && !o.IsDeleted)
                .Select(o => new {
                    o.Id,
                    o.ReceiverName,
                    o.ReceiverAddress,
                    Status = o.Status.ToString(),
                    LastUpdate = o.Logs.Max(l => l.CreatedAt)
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 4. Thêm kho (Chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> PostWarehouse(WarehouseCreateDto dto)
        {
            var warehouse = new Warehouse
            {
                Name = dto.Name,
                Address = dto.Address,
                ProvinceId = dto.ProvinceId
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetWarehouse), new { id = warehouse.Id }, warehouse);
        }

        // 5. Sửa kho (Chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWarehouse(int id, WarehouseCreateDto dto)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return NotFound();

            warehouse.Name = dto.Name;
            warehouse.Address = dto.Address;
            warehouse.ProvinceId = dto.ProvinceId;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cập nhật kho thành công." });
        }

        // 6. Xóa kho (Chỉ Admin)
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouse(int id)
        {
            var warehouse = await _context.Warehouses.FindAsync(id);
            if (warehouse == null) return NotFound();

            // Lưu ý: Kiểm tra xem có đơn hàng nào đang gắn với kho này không trước khi xóa
            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa kho." });
        }
    }
}