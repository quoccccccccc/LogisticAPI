namespace LogisticsAPI.DTOs
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string SenderFullInfo { get; set; } // Ví dụ: "Nguyễn Văn A - 090..."
        public string SenderFullAddress { get; set; } // Gộp từ Số nhà + Quận + Tỉnh

        public string ReceiverFullInfo { get; set; }
        public string ReceiverFullAddress { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal COD { get; set; }
        public string StatusName { get; set; } // "Chờ xử lý", "Đang giao"...

        public DateTime CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}