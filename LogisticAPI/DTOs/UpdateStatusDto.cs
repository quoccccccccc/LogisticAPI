using LogisticsAPI.Models;

namespace LogisticsAPI.DTOs
{
    public class UpdateStatusDto
    {
        public OrderStatus NewStatus { get; set; }
        public string? Note { get; set; }
        public string? Location { get; set; }
        public int? WarehouseId { get; set; }
    }
}