namespace LogisticsAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }

        public string FullName { get; set; }
        public string Phone { get; set; }

        public int RoleId { get; set; }
        public string? AvatarUrl { get; set; }
        public Role Role { get; set; }

        public ICollection<ShipperAssignment> Assignments { get; set; }
    }
}