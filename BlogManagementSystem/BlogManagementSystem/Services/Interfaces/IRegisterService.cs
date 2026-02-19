using BlogManagementSystem.DTO;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Services.Interfaces
{
    public interface IRegisterService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterRequestDto model);
    }
}