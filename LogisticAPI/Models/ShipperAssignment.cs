namespace LogisticsAPI.Models
{
    public class ShipperAssignment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public int ShipperId { get; set; }

        public DateTime AssignedAt { get; set; }

        public Order Order { get; set; }
        public User Shipper { get; set; }
    }
}