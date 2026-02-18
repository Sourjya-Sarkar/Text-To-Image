using BlogManagementSystem.DTO;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Services
{
    public interface IRegisterService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterRequestDto model);
    }
}