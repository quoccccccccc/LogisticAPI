namespace LogisticsAPI.DTOs
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }

        // Trả về các thông số để khách hàng đối soát
        public double Weight { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public decimal Value { get; set; }

        // Bạn có thể thêm thuộc tính tính toán sẵn nếu muốn hiển thị trên giao diện
        public decimal SubTotal => Quantity * Value;
    }
}