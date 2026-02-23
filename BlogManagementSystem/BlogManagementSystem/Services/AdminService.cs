using BlogManagementSystem.Constants;
using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementSystem.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;

        public AdminService(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
            => await _userManager.Users.ToListAsync();

        public async Task<User?> GetUserByIdAsync(string id)
            => await _userManager.FindByIdAsync(id);

        public async Task<IdentityResult> CreateUserAsync(RegisterRequestDto model)
        {
            string baseUsername = model.Email.Split('@')[0];
            string finalUsername = baseUsername;
            int tempCount = 1;
            while (await _userManager.FindByNameAsync(finalUsername) != null)
            {
                finalUsername = $"{baseUsername}{tempCount++}";
            }
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "User with this email already exists."
                });
            }

            if (!string.IsNullOrEmpty(model.PhoneNumber))
            {
                var phoneExists = await _userManager.Users
                    .AnyAsync(u => u.PhoneNumber == model.PhoneNumber);

                if (phoneExists)
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Code = "DuplicatePhoneNumber",
                        Description = "This phone number is already in use."
                    });
                }
            }

            var user = new User
            {
                UserName = finalUsername,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                JoinedDate = DateTime.UtcNow,
                RoleId = model.SelectedRoleId,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                var role = await _roleManager.FindByIdAsync(model.SelectedRoleId.ToString());
                if (role != null)
                {
                    await _userManager.AddToRoleAsync(user, role.Name);
                }
            }
            return result;
        }

        public async Task<IdentityResult> UpdateUserAsync(EditUserDto model)
        {
            var user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            user.UserName = model.Username;
            user.Email = model.Email;
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            return await _userManager.UpdateAsync(user);
        }

        public async Task<IdentityResult> DeleteUserAsync(string id, string currentAdminName)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            if (currentAdminName == user.UserName)
            {
                return IdentityResult.Failed(new IdentityError { Description = "You cannot delete yourself!" });
            }

            return await _userManager.DeleteAsync(user);
        }

        public async Task<(IEnumerable<User> Users, int TotalCount)> GetPagedUsersAsync(int page, int pageSize)
        {
            var query = _userManager.Users; 

            int totalCount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.UserName) 
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, totalCount);
        }
    }
}