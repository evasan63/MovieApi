using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

using MovieCore.DTOs;
using MovieCore.Exceptions;
using MovieData.Identity;
using MovieService.Contracts;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MovieService
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IConfiguration _configuration;

        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(
                user,
                dto.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(e => e.Description));

                throw new BadRequestException(errors);
            }

            var roleResult = await _userManager
                .AddToRoleAsync(user, "User");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(
                    "Could not assign the default user role.");
            }

            _logger.LogInformation(
                "User {UserId} was registered.",
                user.Id);
        }

        public async Task<AuthResponseDto> LoginAsync(
            LoginDto dto)
        {
            var user = await _userManager
                .FindByNameAsync(dto.UserName);

            if (user == null)
            {
                throw new UnauthorizedException(
                    "Invalid username or password.");
            }

            var result = await _signInManager
                .CheckPasswordSignInAsync(
                    user,
                    dto.Password,
                    lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                _logger.LogWarning(
                    "Failed login attempt for user {UserId}.",
                    user.Id);

                throw new UnauthorizedException(
                    "Invalid username or password.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.Id),

                new Claim(
                    ClaimTypes.Name,
                    user.UserName!),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT key is missing.");

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(
                _configuration.GetValue<int>(
                    "Jwt:ExpiresInMinutes", 60));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            _logger.LogInformation(
                "User {UserId} logged in successfully.",
                user.Id);

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token),

                UserName = user.UserName!,
                ExpiresAt = expires,
                Roles = roles
            };
        }
    }
}
