using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class ProductViewModel
    {
		public int ID { get; set; }

        [Required]
        [MaxLength(50)]
		public string ProductName { get; set; }
		public string ProductType { get; set; }
		public int Quantity { get; set; }
		public DateTime ProductionDate { get; set; }
		public DateTime ExpirationDate { get; set; }
        public int ProductCategoryId { get; set; }
        public string? ProductCategoryName { get; set; }
        public bool IsFeatured { get; set; }
    }
}