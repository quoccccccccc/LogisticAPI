using LogisticsAPI.DTOs;

public interface IOrderService
{
    // Hàm tạo đơn hàng và trả về thông tin đã tạo
    Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto);

    // Hàm lấy chi tiết đơn hàng theo ID
    Task<OrderResponseDto> GetOrderByIdAsync(int id);
}