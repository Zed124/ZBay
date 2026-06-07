using System.ComponentModel.DataAnnotations.Schema;
namespace DAL.Entities

{
    [Table("Employee")]
    public class Employee : BaseEntity
    {
            public int ID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateHired { get; set; }
            public string Position { get; set; }
    }
}
