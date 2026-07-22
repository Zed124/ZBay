using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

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
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }
}