using CoursePlatform.Application.DTOs.Auth;
using CoursePlatform.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CoursePlatform.Infrastructure.Authentication
{
    /// <summary>
    /// Service dealing with User Authentication (Login / Register).
    /// Bridges the application logic with ASP.NET Core Identity and JWT generation.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(UserManager<IdentityUser> userManager, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userManager = userManager;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                throw new Exception("Invalid credentials");
            }

            var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email!);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email!
            };
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var userExists = await _userManager.FindByEmailAsync(request.Email);
            if (userExists != null)
            {
                throw new Exception("User already exists");
            }

            var user = new IdentityUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Registration failed: {errors}");
            }

            var token = _jwtTokenGenerator.GenerateToken(user.Id, user.Email!);

            return new AuthResponse
            {
                Token = token,
                Email = user.Email!
            };
        }
    }
}
