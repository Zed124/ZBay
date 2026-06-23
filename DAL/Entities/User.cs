using System.ComponentModel.DataAnnotations.Schema;
namespace DAL.Entities
{
    [Table("User")]
    public class User : BaseEntity
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public int? MobileNo { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }

        // relations
        public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
