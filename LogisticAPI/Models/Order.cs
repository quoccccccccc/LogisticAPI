namespace LogisticsAPI.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Thông tin người gửi
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public string SenderAddress { get; set; } // Chỉ lưu Số nhà, tên đường
        public int SenderDistrictId { get; set; } // KHÓA NGOẠI liên kết tới District
        public District SenderDistrict { get; set; } // Thuộc tính điều hướng

        // Thông tin người nhận
        public string ReceiverName { get; set; }
        public string ReceiverPhone { get; set; }
        public string ReceiverAddress { get; set; } // Chỉ lưu Số nhà, tên đường
        public int ReceiverDistrictId { get; set; } // KHÓA NGOẠI liên kết tới District
        public District ReceiverDistrict { get; set; } // Thuộc tính điều hướng

        public decimal TotalAmount { get; set; }
        public decimal COD { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public int ServiceTypeId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; } // SỬA: string? -> int?

        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; } // SỬA: string? -> int?

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; } // SỬA: string? -> int?

        // Thuộc tính điều hướng giữ nguyên
        public virtual User Creator { get; set; }
        public virtual User Updater { get; set; }
        public virtual User Deleter { get; set; }

        // Thêm các thuộc tính điều hướng này vào class Order
        
        public DateTime? DeliveredAt { get; set; }

        // Các mối quan hệ khác
        public ServiceType ServiceType { get; set; }
        public ICollection<OrderItem> Items { get; set; }
        public ICollection<OrderLog> Logs { get; set; }
        public ICollection<ShipperAssignment> Assignments { get; set; }
    }
}