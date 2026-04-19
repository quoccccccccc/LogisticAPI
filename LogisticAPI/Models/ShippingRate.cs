using System.ComponentModel.DataAnnotations.Schema;

namespace LogisticsAPI.Models
{
    public class ShippingRate
    {
        public int Id { get; set; }

        public int ServiceTypeId { get; set; }
        public int? FromProvinceId { get; set; }
        // Thêm dòng này để liên kết với bảng Province
        [ForeignKey("FromProvinceId")]
        public Province? FromProvince { get; set; }

        public int? ToProvinceId { get; set; }
        // Thêm dòng này để liên kết với bảng Province
        [ForeignKey("ToProvinceId")]
        public Province? ToProvince { get; set; }

        public decimal BasePrice { get; set; }
        public decimal PricePerKg { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        public ServiceType ServiceType { get; set; }
    }
}