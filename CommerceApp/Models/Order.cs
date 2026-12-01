namespace CommerceApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        //User relationship
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
