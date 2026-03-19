namespace LogisticsAPI.Models
{
    public class ShippingRate
    {
        public int Id { get; set; }

        public int ServiceTypeId { get; set; }
        public int? FromProvinceId { get; set; }
        public int? ToProvinceId { get; set; }

        public decimal BasePrice { get; set; }
        public decimal PricePerKg { get; set; }

        public ServiceType ServiceType { get; set; }
    }
}