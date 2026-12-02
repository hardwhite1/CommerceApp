using Microsoft.AspNetCore.Identity;

namespace CommerceApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

        //Navigation properties
        public ICollection<Cart> Carts {get; set; } = new List<Cart>();

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<UserAddress> Addresses { get; set; } = new List<UserAddress>();
    }
}