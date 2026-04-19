namespace LogisticsAPI.DTOs
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string SenderFullInfo { get; set; }
        public string SenderFullAddress { get; set; }
        public string ReceiverFullInfo { get; set; }
        public string ReceiverFullAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal COD { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public string? DeletedByName { get; set; }

        // Danh sách hàng hóa (Có kích thước)
        public List<OrderItemDto> Items { get; set; }
        
        // Danh sách hành trình (Mới thêm)
        public List<OrderLogDto> Logs { get; set; }
    }

    public class OrderLogDto
    {
        public string Status { get; set; }
        public string Location { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}