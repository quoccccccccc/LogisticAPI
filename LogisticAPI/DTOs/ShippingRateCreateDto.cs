namespace LogisticsAPI.DTOs
{
    public class ShippingRateCreateDto
    {
        public int ServiceTypeId { get; set; }
        public int FromProvinceId { get; set; }
        public int ToProvinceId { get; set; }
        public decimal BasePrice { get; set; }
        public decimal PricePerKg { get; set; }
    }
}