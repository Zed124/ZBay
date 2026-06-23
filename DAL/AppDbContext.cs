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
        }

        public DbSet<Sidebar> Sidebars { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
    }
}
