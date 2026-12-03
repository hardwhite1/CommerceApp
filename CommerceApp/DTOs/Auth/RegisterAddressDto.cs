
namespace CommerceApp.DTOs.Auth
{
    public class RegisterAddressDto
    {
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLIne2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public string? PostalCode { get; set; }
        public string Country { get; set; } = string.Empty;
    }
}