using System.ComponentModel.DataAnnotations.Schema;
namespace DAL.Entities
{
    [Table("Product")]
    public class Product : BaseEntity
    {
        public int ID { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }
        public int Quantity { get; set; }
        public DateTime ProductionDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int ProductCategoryId { get; set; }
        public virtual ProductCategory ProductCategory { get; set; }
        public bool IsFeatured { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
