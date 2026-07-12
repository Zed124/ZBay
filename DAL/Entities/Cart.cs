using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Cart")]
    public class Cart
    {
        [Key]
        public int ID { get; set; }

        public int CustomerID { get; set; }

        [ForeignKey(nameof(CustomerID))]
        public Customer Customer { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}