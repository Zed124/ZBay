using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Entities
{
    [Table("Sidebar")]
    public class Sidebar : BaseEntity
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Href { get; set; }
        public string Icon { get; set; }

        // relations
        public virtual ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
