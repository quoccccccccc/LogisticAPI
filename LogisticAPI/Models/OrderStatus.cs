namespace LogisticsAPI.Models
{
    public enum OrderStatus
    {
        Pending,        // Chờ xử lý
        Confirmed,      // Đã xác nhận
        InTransit,      // Đang giao
        AtWarehouse,    // Đã đến kho
        Delivered,      // Đã giao thành công
        Cancelled       // Đã hủy
    }
}