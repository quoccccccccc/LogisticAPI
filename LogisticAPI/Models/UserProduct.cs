namespace LogisticsAPI.Models
{
    public class UserProduct
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string Name { get; set; } // Tên hàng hóa (Vd: Giày Sneaker)

        // Thông số mặc định để tự động điền vào Form
        public double Weight { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string? ImageUrl { get; set; }

        public decimal DefaultValue { get; set; } // Giá trị hàng hóa dự kiến
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}