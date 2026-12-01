
namespace CommerceApp.Models
{
    public class Cart
    {
        public int Id {get; set;}

        //User relationship
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public ICollection<CartItem> CartItems{get; set;} = new List<CartItem>();
    }
}