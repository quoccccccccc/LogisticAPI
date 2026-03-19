namespace LogisticsAPI.Models
{
    public class Role
    {
        public int Id { get; set; }

        public string Name { get; set; } // Admin, Staff, Shipper
        public string Description { get; set; }

        public ICollection<User> Users { get; set; }
    }
}