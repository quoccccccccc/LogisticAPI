namespace LogisticsAPI.DTOs
{
    public class CreateAddressBookDto
    {
        public string ContactName { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressDetail { get; set; }
        public int DistrictId { get; set; }
        public bool IsDefault { get; set; }
    }
}