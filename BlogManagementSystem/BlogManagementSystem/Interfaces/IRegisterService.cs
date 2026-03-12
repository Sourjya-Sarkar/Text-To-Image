using BlogManagementSystem.DTO;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Interfaces
{
    public interface IRegisterService
    {
        Task<IdentityResult> RegisterUserAsync(RegisterRequestDto model);
    }
}