using BlogManagementSystem.Constants;
using BlogManagementSystem.DTO;
using BlogManagementSystem.Models;
using BlogManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;

namespace BlogManagementSystem.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelperFactory _urlHelperFactory;

        public RegisterService(UserManager<User> userManager, 
            SignInManager<User> signInManager, 
            IEmailSender emailSender,
            IHttpContextAccessor httpContextAccessor,
            IUrlHelperFactory urlHelperFactory)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _httpContextAccessor = httpContextAccessor;
            _urlHelperFactory = urlHelperFactory;
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterRequestDto model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "User with this email already exists"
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
                        Description = "This phone number is already registered"
                    });
                }
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email.Split('@')[0],
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = false,
                JoinedDate = DateTime.UtcNow,
                RoleId = ProjectConstants.MemberRoleId
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var httpContext = _httpContextAccessor.HttpContext;

                var urlHelper = _urlHelperFactory.GetUrlHelper(new ActionContext(
                    httpContext,
                    httpContext.GetRouteData(),
                    new ActionDescriptor()
                ));

                var confirmationLink = urlHelper.Action(
                    action: "ConfirmEmail",
                    controller: "Auth",
                    values: new { userId = user.Id, token = token },
                    protocol: httpContext.Request.Scheme);

                await _emailSender.SendEmailAsync(user.Email, "Confirm your account",
                    $"Please confirm your account by <a href='{confirmationLink}'>clicking here</a>.");

                await _userManager.AddToRoleAsync(user, ProjectConstants.MemberRole);
            }

            return result;
        }
    }
}