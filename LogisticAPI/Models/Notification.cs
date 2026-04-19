namespace LogisticsAPI.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public int UserId { get; set; } // Người nhận thông báo
        public User User { get; set; }

        public string Title { get; set; }
        public string Message { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Có thể thêm OrderId để khi bấm vào thông báo thì dẫn đến đơn hàng đó
        public int? OrderId { get; set; }
    }
}