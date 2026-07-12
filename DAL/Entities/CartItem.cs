using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("CartItem")]
    public class CartItem
    {
        [Key]
        public int ID { get; set; }

        public int CartID { get; set; }

        [ForeignKey(nameof(CartID))]
        public Cart Cart { get; set; }

        public int ProductID { get; set; }

        [ForeignKey(nameof(ProductID))]
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}