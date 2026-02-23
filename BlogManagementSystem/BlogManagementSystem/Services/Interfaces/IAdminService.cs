using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Services.Interfaces
{
    public interface IAdminService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(string id);
        Task<IdentityResult> CreateUserAsync(RegisterRequestDto model);
        Task<IdentityResult> UpdateUserAsync(EditUserDto model);
        Task<IdentityResult> DeleteUserAsync(string id, string currentAdminName);
        Task<(IEnumerable<User> Users, int TotalCount)> GetPagedUsersAsync(int page, int pageSize, string currentUserId);
    }
}