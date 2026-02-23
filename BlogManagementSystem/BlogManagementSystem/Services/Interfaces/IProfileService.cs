using BlogManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Services.Interfaces
{
    public interface IProfileService
    {
        Task<User> GetProfileAsync(string userId);
        Task<IdentityResult> UpdateProfileAsync(string userId, string fullName, string phoneNumber);
        Task<IdentityResult> ResetPasswordAsync(string userId, string newPassword);
        Task<IdentityResult> DeleteAccountAsync(string userId);
    }
}
