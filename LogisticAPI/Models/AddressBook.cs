namespace LogisticsAPI.Models
{
    public class AddressBook
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string ContactName { get; set; } // Tên người liên hệ (Vd: Kho Quận 1)
        public string PhoneNumber { get; set; }

        public string AddressDetail { get; set; } // Số nhà, tên đường
        public int DistrictId { get; set; }
        public District District { get; set; }

        public bool IsDefault { get; set; } // Đánh dấu địa chỉ mặc định
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}