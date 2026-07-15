using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(p => p.Roles)
                .WithMany(t => t.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "User_Role",
                    r => r.HasOne<Role>().WithMany().HasForeignKey("RoleID"),
                    l => l.HasOne<User>().WithMany().HasForeignKey("UserID"),
                    j =>
                    {
                        j.HasKey("RoleID", "UserID");
                    }
                );

            modelBuilder.Entity<Sidebar>()
                .HasMany(p => p.Roles)
                .WithMany(t => t.Sidebars)
                .UsingEntity<Dictionary<string, object>>(
                    "Role_Sidebar",
                    r => r.HasOne<Role>().WithMany().HasForeignKey("RoleID"),
                    l => l.HasOne<Sidebar>().WithMany().HasForeignKey("SidebarID"),
                    j =>
                    {
                        j.HasKey("RoleID", "SidebarID");
                    }
                );

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Customer)
                .WithMany(c => c.Carts)
                .HasForeignKey(c => c.CustomerID);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartID);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductID);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerID);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderID);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductID);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.User1)
                .WithMany(c => c.ConversationsAsUser1)
                .HasForeignKey(c => c.User1ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.User2)
                .WithMany(c => c.ConversationsAsUser2)
                .HasForeignKey(c => c.User2ID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(c => c.MessagesSent)
                .HasForeignKey(m => m.SenderID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationID);

            modelBuilder.Entity<Conversation>()
                .ToTable("Conversation");

            modelBuilder.Entity<Message>()
                .ToTable("Messages");
        }

        public DbSet<Sidebar> Sidebars { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Cart> Carts{ get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Conversation> Conversations { get; set; }
        public virtual DbSet<Message> Messages { get; set; }
    }
}
