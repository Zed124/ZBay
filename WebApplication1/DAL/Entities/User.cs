using System.ComponentModel.DataAnnotations.Schema;
namespace WebApplication1.DAL.Entities
{
    [Table("User")]
    public class User
    {
        public int ID { get; set; }

        public string FirstName { get; set; }

        public string? LastName { get; set; }

        public string Email { get; set; }

        public int? MobileNo { get; set; }

        public int? Age { get; set; }

        public string? Gender { get; set; }
    }
}
