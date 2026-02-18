using PersonalFinance.Api.Models.DTOs.Auth;

namespace PersonalFinance.Api.Services;

public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(RegisterDto registerDto, string ipAddress);
    Task<TokenResponse> LoginAsync(LoginDto loginDto, string ipAddress);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken, string ipAddress);
    Task RevokeTokenAsync(string refreshToken, string ipAddress);
    Task<UserDto> GetCurrentUserAsync(Guid userId);
    Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto updateProfileDto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto);
}
