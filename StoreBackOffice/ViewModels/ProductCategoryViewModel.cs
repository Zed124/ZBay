namespace WebApplication1.ViewModels
{
    public class ProductCategoryViewModel
    {
        public int ID { get; set; }
        public string CategoryName { get; set; }
        public string? ImagePath { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}