namespace LogisticAPI.Controllers
{
    public class CreateOrderDto
    {
        // Thông tin người gửi
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public string SenderAddress { get; set; }
        public int SenderDistrictId { get; set; } // Thêm để lưu vào Model

        // Thông tin người nhận
        public string ReceiverName { get; set; }
        public string ReceiverPhone { get; set; }
        public string ReceiverAddress { get; set; }
        public int ReceiverDistrictId { get; set; } // Thêm để lưu vào Model

        public int ServiceTypeId { get; set; }
        public decimal COD { get; set; }

        // Danh sách hàng hóa đi kèm
        public List<CreateOrderItemDto> Items { get; set; }
    }

    public class CreateOrderItemDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }   
        public double Weight { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public decimal Value { get; set; }
    }
}