using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Context;
using Domain;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BL.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<TbUser> _userManager;
        private readonly SignInManager<TbUser> _signInManager;
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(
            UserManager<TbUser> userManager,
            SignInManager<TbUser> signInManager,
            IConfiguration config,
            AppDbContext db,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
            _db = db;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        // =====================================================================
        // REGISTER
        // =====================================================================
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return Fail("Email is already registered.");

            var user = new TbUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = $"{dto.FirstName} {dto.LastName}".Trim()
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return Fail(result.Errors.Select(e => e.Description));

            return await BuildAuthResponse(user);
        }

        // =====================================================================
        // LOGIN
        // =====================================================================
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Fail("Invalid email or password.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);
            if (!result.Succeeded)
                return Fail(result.IsLockedOut
                    ? "Account is locked out. Try again in 15 minutes."
                    : "Invalid email or password.");

            return await BuildAuthResponse(user);
        }

        // =====================================================================
        // GOOGLE LOGIN
        // =====================================================================
        public async Task<AuthResponseDto> GoogleLoginAsync(
            GoogleAuthDto dto,
            string? ipAddress = null,
            string? deviceInfo = null)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _config["Google:ClientId"] }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, settings);
            }
            catch
            {
                return Fail("Invalid or expired Google token.");
            }

            var user = await _userManager.FindByEmailAsync(payload.Email);
            if (user == null)
            {
                user = new TbUser
                {
                    UserName = payload.Email,
                    Email = payload.Email,
                    FullName = payload.Name ?? payload.Email,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(user);
                if (!result.Succeeded)
                    return Fail(result.Errors.Select(e => e.Description));
            }

            return await BuildAuthResponse(user, ipAddress, deviceInfo);
        }

        // =====================================================================
        // REFRESH TOKEN  (rotate — one-time use)
        // =====================================================================
        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
        {
            // Validate JWT structure (allow expired — we check refresh token instead)
            var principal = GetPrincipalFromExpiredToken(dto.AccessToken);
            if (principal == null)
                return Fail("Invalid access token.");

            var userId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var stored = await _db.TbRefreshTokens
                .FirstOrDefaultAsync(r => r.Token == dto.RefreshToken && r.UserId == userId);

            if (stored == null || stored.IsRevoked || stored.ExpiresAt < DateTime.UtcNow)
                return Fail("Refresh token is invalid or has expired. Please log in again.");

            // Revoke old token immediately (rotation)
            stored.IsRevoked = true;
            await _db.SaveChangesAsync();

            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return Fail("User not found.");

            return await BuildAuthResponse(user, stored.IpAddress, stored.DeviceInfo);
        }

        // =====================================================================
        // LOGOUT — revoke a specific session's refresh token
        // =====================================================================
        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var stored = await _db.TbRefreshTokens
                .FirstOrDefaultAsync(r => r.Token == refreshToken);

            if (stored == null || stored.IsRevoked) return false;

            stored.IsRevoked = true;
            await _db.SaveChangesAsync();
            return true;
        }

        // =====================================================================
        // READ OPERATIONS
        // =====================================================================
        public async Task<UserInfoDto?> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return ToUserInfoDto(user, roles);
        }

        public async Task<UserInfoDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);
            return ToUserInfoDto(user, roles);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();
            return _mapper.Map<List<UserDto>>(users);
        }

        // =====================================================================
        // GET CURRENT USER ID
        // =====================================================================
        public Guid GetLoggedInUser()
        {
            var id = _httpContextAccessor.HttpContext?
                .User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(id, out var guid) ? guid : Guid.Empty;
        }

        // =====================================================================
        // PRIVATE HELPERS
        // =====================================================================

        private async Task<AuthResponseDto> BuildAuthResponse(
            TbUser user,
            string? ipAddress = null,
            string? deviceInfo = null)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (accessToken, expiry) = GenerateJwtToken(user, roles);
            var refreshToken = GenerateRefreshToken();

            var refreshDays = int.TryParse(_config["Jwt:RefreshExpiryDays"], out var d) ? d : 7;

            _db.TbRefreshTokens.Add(new TbRefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshDays),
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress,
                DeviceInfo = deviceInfo
            });
            await _db.SaveChangesAsync();

            return new AuthResponseDto
            {
                Success = true,
                Token = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = expiry,
                User = ToUserInfoDto(user, roles)
            };
        }

        private (string token, DateTime expiry) GenerateJwtToken(TbUser user, IList<string> roles)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var minutes = int.TryParse(_config["Jwt:ExpiresInMinutes"], out var m) ? m : 60;
            var expiry = DateTime.UtcNow.AddMinutes(minutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(JwtRegisteredClaimNames.GivenName, user.FullName ?? "")
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: creds);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiry);
        }

        private static string GenerateRefreshToken()
        {
            var bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }

        private ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            try
            {
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,           // allow expired
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _config["Jwt:Issuer"],
                    ValidAudience = _config["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_config["Jwt:Key"]!))
                };
                return new JwtSecurityTokenHandler().ValidateToken(token, parameters, out _);
            }
            catch { return null; }
        }

        private static UserInfoDto ToUserInfoDto(TbUser user, IList<string> roles) => new()
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName ?? string.Empty,
            Role = roles.FirstOrDefault()
        };

        private static AuthResponseDto Fail(string message) =>
            new() { Success = false, Errors = new[] { message } };

        private static AuthResponseDto Fail(IEnumerable<string> errors) =>
            new() { Success = false, Errors = errors };
    }
}
