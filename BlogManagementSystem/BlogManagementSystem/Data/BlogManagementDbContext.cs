using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementSystem.Data
{
    public class BlogManagementDbContext : IdentityDbContext<User, Role, Guid>
    {
        public BlogManagementDbContext(DbContextOptions<BlogManagementDbContext> options)
            : base(options) { }

        public DbSet<Content> content { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.HasDefaultSchema("identity");

            builder.Entity<Role>()
                .Property(r => r.Name)
                .HasColumnName("RoleName");

            builder.Entity<Role>()
                .Property(r => r.NormalizedName)
                .HasColumnName("NormalizedRoleName");

            builder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Content>()
              .HasKey(e => e.Id);

            builder.Entity<Content>()
              .HasOne(c => c.Author)
              .WithMany(u => u.Blogs)
              .HasForeignKey(c => c.AuthorId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.Seed();
        }
    }
}
