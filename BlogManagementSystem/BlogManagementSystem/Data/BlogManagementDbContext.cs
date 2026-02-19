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

            var adminRoleId = new Guid("8d28701a-8267-463d-82c8-8a8929e00669");
            var memberRoleId = new Guid("46061320-c2d1-4286-8a7e-128c7756f7e8");
            var adminUserId = new Guid("2503e155-e26f-43df-b964-4e1d2d568a6f");

            builder.Entity<Role>().HasData(
                new Role
                {
                    Id = adminRoleId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = adminRoleId.ToString()
                },
                new Role
                {
                    Id = memberRoleId,
                    Name = "Member",
                    NormalizedName = "MEMBER",
                    ConcurrencyStamp = memberRoleId.ToString()
                }
            );

            var hasher = new PasswordHasher<User>();
            var adminUser = new User
            {
                Id = adminUserId,
                FullName = "Admin User",
                Email = "admin@blog.com",
                UserName = "admin@blog.com",
                NormalizedEmail = "ADMIN@BLOG.COM",
                NormalizedUserName = "ADMIN@BLOG.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                JoinedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };

            adminUser.PasswordHash = hasher.HashPassword(adminUser, "YourComplexPassword123!");

            builder.Entity<User>().HasData(adminUser);

            builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid>
            {
                RoleId = adminRoleId,
                UserId = adminUserId
            });
            builder.Entity<Content>()
              .HasKey(e => e.Id);

            builder.Entity<Content>()
              .HasOne(c => c.Author)
              .WithMany(u => u.Blogs)
              .HasForeignKey(c => c.AuthorId)
              .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
