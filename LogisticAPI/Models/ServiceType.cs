namespace LogisticsAPI.Models
{
    public class ServiceType
    {
        public int Id { get; set; }

        public string Name { get; set; } // Nhanh, tiết kiệm
        public string Description { get; set; }

        public int EstimatedHours { get; set; }

        public ICollection<ShippingRate> ShippingRates { get; set; }
    }
}