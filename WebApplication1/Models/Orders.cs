using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Orders
    {
        [Key]
        public Guid OrderId { get; set; }

        public Guid UserId { get; set; }
        public Users? User { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }

        public ICollection<OrderItems> OrderItems { get; set; }
            = new List<OrderItems>();
    }
}