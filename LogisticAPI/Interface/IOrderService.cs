using LogisticAPI.Controllers;
using LogisticsAPI.DTOs;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto, string userId);
    Task<OrderResponseDto?> GetOrderByIdAsync(int id);

    // THỐNG NHẤT HÀM NÀY: Dùng int cho newStatus để khớp với DTO
    Task<bool> UpdateOrderStatusAsync(int id, int newStatus, string note, string location, int? warehouseId, int updatedById);

    Task<bool> DeleteOrderAsync(int orderId, string updatedBy);
    Task<List<OrderResponseDto>> GetOrdersByUserIdAsync(string userId);
    Task<List<OrderResponseDto>> GetAllOrdersAsync();
}