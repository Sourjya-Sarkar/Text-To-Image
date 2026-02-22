using BlogManagementSystem.Constants;
using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementSystem.Data
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder builder)
        {
            builder.Entity<Role>().HasData(
                new Role
                {
                    Id = ProjectConstants.AdminRoleId,
                    Name = ProjectConstants.AdminRole,
                    NormalizedName = ProjectConstants.AdminRole.ToUpper(),
                    ConcurrencyStamp = ProjectConstants.AdminRoleId.ToString()
                },
                new Role
                {
                    Id = ProjectConstants.MemberRoleId,
                    Name = ProjectConstants.MemberRole,
                    NormalizedName = ProjectConstants.MemberRole.ToUpper(),
                    ConcurrencyStamp = ProjectConstants.MemberRoleId.ToString()
                }
            );

            var hasher = new PasswordHasher<User>();
            var adminUser = new User
            {
                Id = ProjectConstants.AdminUserId,
                FullName = "Admin User",
                Email = ProjectConstants.AdminEmail,
                UserName = ProjectConstants.AdminEmail.Split('@')[0],
                RoleId = ProjectConstants.AdminRoleId,
                NormalizedEmail = ProjectConstants.AdminEmail.ToUpper(),
                NormalizedUserName = ProjectConstants.AdminEmail.Split('@')[0].ToUpper(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                JoinedDate = DateTime.UtcNow
            };

            var secondAdminUser = new User
            {
                Id = ProjectConstants.SecondAdminUserId,
                FullName = "Secondary Admin User",
                Email = ProjectConstants.SecondAdminEmail,
                UserName = ProjectConstants.SecondAdminEmail.Split('@')[0],
                RoleId = ProjectConstants.AdminRoleId,
                NormalizedEmail = ProjectConstants.SecondAdminEmail.ToUpper(),
                NormalizedUserName = ProjectConstants.SecondAdminEmail.Split('@')[0].ToUpper(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                JoinedDate = DateTime.UtcNow
            };

            adminUser.PasswordHash = hasher.HashPassword(adminUser, ProjectConstants.AdminPassword);
            secondAdminUser.PasswordHash = hasher.HashPassword(secondAdminUser, ProjectConstants.SecondAdminPassword);

            builder.Entity<User>().HasData(adminUser);
            builder.Entity<User>().HasData(secondAdminUser);

            builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid>
            {
                RoleId = ProjectConstants.AdminRoleId,
                UserId = ProjectConstants.AdminUserId
            });
            builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid>
            {
                RoleId = ProjectConstants.AdminRoleId,
                UserId = ProjectConstants.SecondAdminUserId
            });
        }
    }
}