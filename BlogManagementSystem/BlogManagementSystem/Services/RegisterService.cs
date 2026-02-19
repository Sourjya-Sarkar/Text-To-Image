using BlogManagementSystem.Constants;
using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BlogManagementSystem.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public RegisterService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterRequestDto model)
        {

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                //return IdentityResult.Failed(new IdentityError { Description = "User with this email already exists." });
                throw new HttpRequestException("User with this email already exists", null, System.Net.HttpStatusCode.Conflict);
            }

    
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,
                JoinedDate = DateTime.UtcNow,
                RoleId = ProjectConstants.MemberRoleId
            };


            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, ProjectConstants.MemberRole);

                await _signInManager.SignInAsync(user, isPersistent: false);
            }

            return result;
        }
    }
}