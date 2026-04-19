using LogisticAPI.Controllers;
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

        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto, string userId)
        {
            double realWeight = dto.Items?.Sum(i => i.Weight * i.Quantity) ?? 0;
            double volumetricWeight = dto.Items?.Sum(i => (i.Length * i.Width * i.Height / 5000.0) * i.Quantity) ?? 0;
            double finalWeight = Math.Max(realWeight, volumetricWeight);
            if (finalWeight < 0.5) finalWeight = 0.5;

            var senderDistrict = await _context.Districts.AsNoTracking().FirstOrDefaultAsync(d => d.Id == dto.SenderDistrictId);
            var receiverDistrict = await _context.Districts.AsNoTracking().FirstOrDefaultAsync(d => d.Id == dto.ReceiverDistrictId);

            if (senderDistrict == null || receiverDistrict == null)
                throw new Exception("Địa chỉ Quận/Huyện không hợp lệ.");

            var rate = await _context.ShippingRates.AsNoTracking().FirstOrDefaultAsync(r =>
                r.FromProvinceId == senderDistrict.ProvinceId &&
                r.ToProvinceId == receiverDistrict.ProvinceId &&
                r.ServiceTypeId == dto.ServiceTypeId);

            decimal shippingFee = 30000;
            if (rate != null)
            {
                shippingFee = rate.BasePrice;
                if (finalWeight > 1) shippingFee += (decimal)(finalWeight - 1) * rate.PricePerKg;
            }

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
                CreatedBy = int.Parse(userId), // Ép kiểu sang int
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
                Logs = new List<OrderLog>
                {
                    new OrderLog { Note = "Đơn hàng đã được khởi tạo thành công.", Status = OrderStatus.Pending, Location = "Hệ thống", CreatedAt = DateTime.UtcNow }
                }
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return await GetOrderByIdAsync(order.Id) ?? throw new Exception("Lỗi sau khi tạo đơn.");
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, int newStatus, string note, string location, int? warehouseId, int updatedById)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) throw new Exception("Đơn hàng không tồn tại");

            // FIX LỖI: Ép kiểu int sang Enum OrderStatus
            order.Status = (OrderStatus)newStatus;

            order.UpdatedBy = updatedById;
            order.UpdatedAt = DateTime.Now;

            // FIX LỖI: Kiểm tra lại tên cột trong Model Order của bạn
            // Nếu trong Model Order bạn đặt là WarehouseId thì dùng: order.WarehouseId = warehouseId;
            // Tôi giả định bạn chưa có cột này nên sẽ tạm comment hoặc bạn phải thêm vào Model Order
            // order.CurrentWarehouseId = warehouseId; 

            var log = new OrderLog
            {
                OrderId = id,
                // FIX LỖI: Log Status là Enum thì gán thẳng Enum, nếu là String thì .ToString()
                Status = (OrderStatus)newStatus,
                Location = location,
                Note = note,
                CreatedAt = DateTime.Now
            };
            _context.OrderLogs.Add(log);

            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .Include(o => o.SenderDistrict).ThenInclude(d => d.Province)
                .Include(o => o.ReceiverDistrict).ThenInclude(d => d.Province)
                .Include(o => o.Items)
                .Include(o => o.Logs)
                .Include(o => o.Creator)
                .Include(o => o.Updater)
                .Include(o => o.Deleter) // Load thêm người xóa
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);

            return order == null ? null : MapToResponseDto(order);
        }

        public async Task<List<OrderResponseDto>> GetOrdersByUserIdAsync(string userId)
        {
            int uId = int.Parse(userId);
            var orders = await _context.Orders
                .Include(o => o.SenderDistrict).ThenInclude(d => d.Province)
                .Include(o => o.ReceiverDistrict).ThenInclude(d => d.Province)
                .Include(o => o.Items)
                .Include(o => o.Creator)
                .Where(o => o.CreatedBy == uId && !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return orders.Select(MapToResponseDto).ToList();
        }

        public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.SenderDistrict).ThenInclude(d => d.Province)
                .Include(o => o.ReceiverDistrict).ThenInclude(d => d.Province)
                .Include(o => o.Items)
                .Include(o => o.Creator)
                .Include(o => o.Updater)
                .Where(o => !o.IsDeleted)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return orders.Select(MapToResponseDto).ToList();
        }

        private static OrderResponseDto MapToResponseDto(Order order)
        {
            return new OrderResponseDto
            {
                Id = order.Id,
                SenderFullInfo = $"{order.SenderName} ({order.SenderPhone})",
                SenderFullAddress = $"{order.SenderAddress}, {order.SenderDistrict?.Name}, {order.SenderDistrict?.Province?.Name}",
                ReceiverFullInfo = $"{order.ReceiverName} ({order.ReceiverPhone})",
                ReceiverFullAddress = $"{order.ReceiverAddress}, {order.ReceiverDistrict?.Name}, {order.ReceiverDistrict?.Province?.Name}",
                TotalAmount = order.TotalAmount,
                COD = order.COD,
                StatusName = order.Status.ToString(),
                CreatedAt = order.CreatedAt,

                // Hiển thị Tên người dùng, nếu không có thì hiện ID dưới dạng chuỗi
                CreatedByName = order.Creator?.FullName ?? order.CreatedBy?.ToString(),
                UpdatedByName = order.Updater?.FullName ?? order.UpdatedBy?.ToString(),
                DeletedByName = order.Deleter?.FullName ?? order.DeletedBy?.ToString(),

                Items = order.Items?.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    Weight = i.Weight,
                    Value = i.Value,
                    Length = i.Length,
                    Width = i.Width,
                    Height = i.Height
                }).ToList(),

                Logs = order.Logs?.OrderByDescending(l => l.CreatedAt).Select(l => new OrderLogDto
                {
                    Status = l.Status.ToString(),
                    Location = l.Location,
                    Note = l.Note,
                    CreatedAt = l.CreatedAt
                }).ToList()
            };
        }

        public async Task<bool> DeleteOrderAsync(int orderId, string updatedBy)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
            if (order == null) throw new Exception("Không tìm thấy đơn hàng.");

            // Đơn hàng đang đi rồi thì không cho xóa
            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Cancelled)
                throw new Exception("Không thể xóa đơn hàng đang vận chuyển.");

            order.IsDeleted = true;
            order.DeletedAt = DateTime.UtcNow;

            // updatedBy từ controller truyền sang thường là userId (string)
            if (int.TryParse(updatedBy, out int adminId))
            {
                order.DeletedBy = adminId;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}