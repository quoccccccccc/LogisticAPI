namespace LogisticsAPI.Models
{
    public class OrderLog
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public OrderStatus Status { get; set; }

        public string Location { get; set; } = string.Empty;

        public string Note { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Order Order { get; set; }
    }
}