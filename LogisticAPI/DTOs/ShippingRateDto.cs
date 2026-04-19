namespace LogisticsAPI.DTOs
{
    public class ShippingRateDto
    {
        public int Id { get; set; }
        public string ServiceTypeName { get; set; }
        public string FromProvinceName { get; set; }
        public string ToProvinceName { get; set; }
        public decimal BasePrice { get; set; }
        public decimal PricePerKg { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}