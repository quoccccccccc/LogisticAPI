namespace LogisticsAPI.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string ProductName { get; set; }
        public int Quantity { get; set; }

        public double Weight { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public decimal Value { get; set; }

        public Order Order { get; set; }
    }
}