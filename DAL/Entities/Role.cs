using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Role")]
    public class Role : BaseEntity
    {
        public int ID { get; set; }
        public string Name { get; set; }

        // relations
        public virtual ICollection<User> Users { get; set; } = new List<User>();
        public virtual ICollection<Sidebar> Sidebars { get; set; } = new List<Sidebar>();
    }
}
