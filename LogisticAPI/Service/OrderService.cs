using LogisticsAPI.Data;
using LogisticsAPI.DTOs;
using LogisticsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticsAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        // 1. HÀM TẠO ĐƠN HÀNG (CREATE)
        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto)
        {
            // Bước A: Tính tổng cân nặng từ danh sách Items trong DTO
            double totalWeight = dto.Items != null ? dto.Items.Sum(i => i.Weight * i.Quantity) : 0;

            // Bước B: Lấy thông tin Quận/Huyện để tìm ProvinceId (Tra bảng giá)
            var senderDistrict = await _context.Districts.FindAsync(dto.SenderDistrictId);
            var receiverDistrict = await _context.Districts.FindAsync(dto.ReceiverDistrictId);

            if (senderDistrict == null || receiverDistrict == null)
            {
                throw new Exception("Địa chỉ Quận/Huyện không hợp lệ.");
            }

            // Bước C: Tìm bảng giá dựa trên Tuyến đường (Tỉnh đi -> Tỉnh đến) và Dịch vụ
            var rate = await _context.ShippingRates.FirstOrDefaultAsync(r =>
                r.FromProvinceId == senderDistrict.ProvinceId &&
                r.ToProvinceId == receiverDistrict.ProvinceId &&
                r.ServiceTypeId == dto.ServiceTypeId);

            // Bước D: Tính phí vận chuyển (Nếu không thấy giá thì mặc định 30,000đ)
            decimal shippingFee = 30000;
            if (rate != null)
            {
                shippingFee = rate.BasePrice + (decimal)(totalWeight * (double)rate.PricePerKg);
            }

            // Bước E: Khởi tạo Object Order
            var order = new Order
            {
                SenderName = dto.SenderName,
                SenderPhone = dto.SenderPhone,
                SenderAddress = dto.SenderAddress,
                SenderDistrictId = dto.SenderDistrictId,

                ReceiverName = dto.ReceiverName,
                ReceiverPhone = dto.ReceiverPhone,
                ReceiverAddress = dto.ReceiverAddress,
                ReceiverDistrictId = dto.ReceiverDistrictId,

                TotalAmount = shippingFee,
                COD = dto.COD,
                Status = OrderStatus.Pending,
                ServiceTypeId = dto.ServiceTypeId,
                CreatedAt = DateTime.UtcNow,

                // Map danh sách món hàng
                Items = dto.Items?.Select(i => new OrderItem
                {
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Weight = i.Weight,
                    Length = i.Length,
                    Width = i.Width,
                    Height = i.Height,
                    Value = i.Value
                }).ToList(),

                // Tự động tạo Log đầu tiên cho đơn hàng
                Logs = new List<OrderLog>
                {
                    new OrderLog
                    {
                        Note = "Đơn hàng đã được khởi tạo thành công.",
                        Status = OrderStatus.Pending,
                        Location = "Hệ thống",
                        CreatedAt = DateTime.UtcNow
                    }
                }
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Sau khi lưu thành công, dùng hàm GetById bên dưới để trả về DTO đầy đủ thông tin
            return await GetOrderByIdAsync(order.Id);
        }

        // 2. HÀM LẤY CHI TIẾT ĐƠN HÀNG (GET BY ID)
        public async Task<OrderResponseDto> GetOrderByIdAsync(int id)
        {
            // Sử dụng Include để lấy dữ liệu từ các bảng liên quan (Join)
            var order = await _context.Orders
                .Include(o => o.SenderDistrict).ThenInclude(d => d.Province)
                .Include(o => o.ReceiverDistrict).ThenInclude(d => d.Province)
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return null;

            // Chuyển đổi Model thành Response DTO để hiển thị
            return new OrderResponseDto
            {
                Id = order.Id,
                SenderFullInfo = $"{order.SenderName} ({order.SenderPhone})",
                SenderFullAddress = $"{order.SenderAddress}, {order.SenderDistrict.Name}, {order.SenderDistrict.Province.Name}",

                ReceiverFullInfo = $"{order.ReceiverName} ({order.ReceiverPhone})",
                ReceiverFullAddress = $"{order.ReceiverAddress}, {order.ReceiverDistrict.Name}, {order.ReceiverDistrict.Province.Name}",

                TotalAmount = order.TotalAmount,
                COD = order.COD,
                StatusName = order.Status.ToString(),
                CreatedAt = order.CreatedAt,

                Items = order.Items?.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Weight = i.Weight,
                    Value = i.Value
                }).ToList()
            };
        }
    }
}