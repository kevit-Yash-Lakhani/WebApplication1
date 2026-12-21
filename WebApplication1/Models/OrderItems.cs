using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class OrderItems
    {
        [Key]
        public Guid OrderItemId { get; set; }

        public Guid OrderId { get; set; }
        public Orders? Order { get; set; }

        public Guid ProductId { get; set; }
        public Products? Product { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}