using Asp.Versioning;
using ECommerce.Application.DTOs.Auth;
using ECommerce.Shared.Exceptions;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers.V1
{

    [ApiController]
    [ApiVersion("1.0")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class AuthController : VersionControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] UserRegisterDto registerRequest)
        {

            var result = await _authService.RegisterAsync(registerRequest);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [EnableRateLimiting("fixed")]
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] UserLoginDto tokenRequest)
        {

            var result = await _authService.LoginAsync(tokenRequest);

            if (!string.IsNullOrWhiteSpace(result.RefreshToken))
                SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

            return Ok(result);      
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("addrole")]
        public async Task<IActionResult> AddRoleAsync([FromBody] AddUserToRoleRequest request)
        {

            await _authService.AddRoleAsync(request);

            return NoContent();
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshTokenAsync()
        {
            var refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                throw new BadRequestException("Refresh token is missing");

            var result = await _authService.RefreshTokenAsync(refreshToken);

            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

            return Ok(result);
        }

        private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,  
                SameSite = SameSiteMode.Strict,
                Expires = expires.ToLocalTime()
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }

        [HttpPost("revoke-token")]
        public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenDto revokeToken)
        {
            var token = revokeToken?.Token ?? Request.Cookies["refreshToken"]; //get token from revoketokendto from user , or from cookies 

            if (string.IsNullOrEmpty(token))
                throw new BadRequestException("Refresh Token is required");

            var result = await _authService.RevokeTokenAsync(token);

            if (!result)
                throw new UnauthorizedException("Invalid refresh token");

            return Ok();
        }
    }
}
