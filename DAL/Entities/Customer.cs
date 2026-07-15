using DAL.Entities;
using System.ComponentModel.DataAnnotations;

public class Customer
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; }

    [Required]
    [StringLength(50)]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    public DateTime CreatedDate { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Conversation> ConversationsAsUser1 { get; set; } = new List<Conversation>();

    public virtual ICollection<Conversation> ConversationsAsUser2 { get; set; } = new List<Conversation>();

    public virtual ICollection<Message> MessagesSent { get; set; } = new List<Message>();
}
