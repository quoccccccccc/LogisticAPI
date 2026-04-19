namespace LogisticsAPI.Models
{
    public class OrderLog
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }

        // Thay vì chỉ dùng string Location, hãy thêm WarehouseId để biết chính xác kho nào
        public int? WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }

        public string Location { get; set; } = string.Empty; // Vẫn giữ để ghi địa chỉ tự do nếu cần
        public string Note { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Order Order { get; set; }
    }
}