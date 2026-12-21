namespace WebApplication1.Models
{
    public class Cart
    {
        public Guid CartId { get; set; }
        public Guid UserId { get; set; }
        public Users? User { get; set; }
        public List<CartItems>? CartItems { get; set; }
        public decimal CartAmount { get; set; }
    }
}
