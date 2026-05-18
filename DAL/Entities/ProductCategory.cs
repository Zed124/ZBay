using System.ComponentModel.DataAnnotations.Schema;
namespace DAL.Entities
{
    [Table("ProductCategory")]
    public class ProductCategory
    {
        public int ID { get; set; }
        public string CategoryName { get; set; }
    }
}
