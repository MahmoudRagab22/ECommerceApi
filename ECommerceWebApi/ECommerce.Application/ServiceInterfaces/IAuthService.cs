using ECommerce.Application.DTOs.Auth;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(UserRegisterDto request);
        Task<AuthResponse> LoginAsync(UserLoginDto request);
        Task AddRoleAsync(AddUserToRoleRequest request);
        Task<AuthResponse> RefreshTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string token);
    }
}
