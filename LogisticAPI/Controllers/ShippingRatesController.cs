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
    public class ShippingRatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShippingRatesController(AppDbContext context)
        {
            _context = context;
        }

        #region --- NGHIỆP VỤ CHÍNH: TÍNH PHÍ VẬN CHUYỂN (PUBLIC) ---

        // API dành cho khách hàng tính phí thử (Không cần đăng nhập)
        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateRate([FromBody] CalculateRequest request)
        {
            // 1. Lấy thông tin Quận/Huyện để xác định Tỉnh/Thành
            var senderDistrict = await _context.Districts.FindAsync(request.SenderDistrictId);
            var receiverDistrict = await _context.Districts.FindAsync(request.ReceiverDistrictId);

            if (senderDistrict == null || receiverDistrict == null)
                return BadRequest(new { Message = "Địa chỉ quận/huyện không hợp lệ." });

            // 2. Tìm bảng giá dựa trên cặp Tỉnh Gửi - Tỉnh Nhận và Loại dịch vụ
            var rate = await _context.ShippingRates
                .Include(r => r.ServiceType)
                .FirstOrDefaultAsync(r => r.FromProvinceId == senderDistrict.ProvinceId &&
                                          r.ToProvinceId == receiverDistrict.ProvinceId &&
                                          r.ServiceTypeId == request.ServiceTypeId);

            if (rate == null)
                return NotFound(new { Message = "Tuyến đường này chưa được cấu hình giá cước." });

            // 3. Xử lý trọng lượng: Lấy Max(Trọng lượng thực, Trọng lượng quy đổi)         
            // Công thức: (Dài x Rộng x Cao) / 5000
            double volumetricWeight = (request.Length * request.Width * request.Height) / 5000;
            double finalWeight = Math.Max(request.Weight, volumetricWeight);

            // Mặc định tính ít nhất 0.5kg cho các phong bì/hàng siêu nhẹ
            finalWeight = Math.Max(finalWeight, 0.5);

            // 4. Tính toán số tiền cuối cùng
            decimal totalAmount = rate.BasePrice;

            // Nếu hàng vượt quá 1kg mới bắt đầu cộng thêm phí theo mỗi kg tiếp theo
            if (finalWeight > 1)
            {
                totalAmount += (decimal)(finalWeight - 1) * rate.PricePerKg;
            }

            return Ok(new
            {
                Success = true,
                FromProvince = senderDistrict.Name,
                ToProvince = receiverDistrict.Name,
                WeightCalculated = finalWeight,
                BasePrice = rate.BasePrice,
                PricePerKg = rate.PricePerKg,
                TotalAmount = totalAmount,
                ServiceName = rate.ServiceType?.Name
            });
        }
        #endregion

        #region --- QUẢN LÝ DANH MỤC (DÀNH RIÊNG CHO ADMIN) ---

        // 1. Lấy danh sách bảng giá (Đã dùng Select để tránh vòng lặp JSON)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetShippingRates()
        {
            var rates = await _context.ShippingRates
                .Include(r => r.ServiceType)
                .Include(r => r.FromProvince)
                .Include(r => r.ToProvince)
                .Select(r => new {
                    r.Id,
                    FromProvince = r.FromProvince.Name,
                    ToProvince = r.ToProvince.Name,
                    ServiceType = r.ServiceType.Name,
                    r.BasePrice,
                    r.PricePerKg,
                    r.CreatedAt
                })
                .OrderBy(r => r.FromProvince)
                .ToListAsync();

            return Ok(rates);
        }

        // 2. Thêm bảng giá mới (Dùng DTO để Payload sạch sẽ)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> PostShippingRate(ShippingRateCreateDto dto)
        {
            // Kiểm tra tuyến đường này đã có giá chưa
            bool exists = await _context.ShippingRates.AnyAsync(r =>
                r.FromProvinceId == dto.FromProvinceId &&
                r.ToProvinceId == dto.ToProvinceId &&
                r.ServiceTypeId == dto.ServiceTypeId);

            if (exists)
                return BadRequest(new { message = "Tuyến đường và loại dịch vụ này đã tồn tại bảng giá!" });

            var shippingRate = new ShippingRate
            {
                ServiceTypeId = dto.ServiceTypeId,
                FromProvinceId = dto.FromProvinceId,
                ToProvinceId = dto.ToProvinceId,
                BasePrice = dto.BasePrice,
                PricePerKg = dto.PricePerKg,
                CreatedAt = DateTime.UtcNow
            };

            _context.ShippingRates.Add(shippingRate);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm bảng giá thành công", id = shippingRate.Id });
        }

        // 3. Cập nhật bảng giá (Bổ sung để ông đỡ phải xóa đi tạo lại)
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateShippingRate(int id, ShippingRateCreateDto dto)
        {
            var rate = await _context.ShippingRates.FindAsync(id);
            if (rate == null) return NotFound(new { message = "Không tìm thấy bảng giá" });

            rate.ServiceTypeId = dto.ServiceTypeId;
            rate.FromProvinceId = dto.FromProvinceId;
            rate.ToProvinceId = dto.ToProvinceId;
            rate.BasePrice = dto.BasePrice;
            rate.PricePerKg = dto.PricePerKg;
            rate.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cập nhật bảng giá thành công" });
        }

        // 4. Xóa bảng giá
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShippingRate(int id)
        {
            var rate = await _context.ShippingRates.FindAsync(id);
            if (rate == null) return NotFound(new { message = "Không tìm thấy bảng giá" });

            _context.ShippingRates.Remove(rate);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa bảng giá thành công" });
        }
        #endregion
    }
}