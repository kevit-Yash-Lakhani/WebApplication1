using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class CartItems
    {
        [Key]
        public Guid CartItemId { get; set; }
        public Guid CartId { get; set; }
        public Guid ProductId { get; set; }
        public Products? product { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public Cart? Cart { get; set; }

    }
}
