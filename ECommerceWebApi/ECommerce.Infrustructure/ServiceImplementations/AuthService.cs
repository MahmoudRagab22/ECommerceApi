using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ECommerce.Api.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.DTOs.Auth;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtOptions _jwt;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IOptions<JwtOptions> jwt)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = jwt.Value;
        }

        public async Task<AuthResponse> RegisterAsync(UserRegisterDto model)
        {

            if (await _userManager.FindByEmailAsync(model.Email) != null) 
            {
                throw new BadRequestException("Email is Already Registered !");
            }

            if(await _userManager.FindByNameAsync(model.Username) != null)
            {
                throw new BadRequestException("Username is Already Registered !");
            }

            var user = new ApplicationUser
            {
                UserName = model.Username,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);

                throw new BadRequestException(string.Join(", ", errors));
            }

            await _userManager.AddToRoleAsync(user, "User");

            var jwtSecurityToken = await CreateJwtToken(user);

            return new AuthResponse
            {
                Email = user.Email,
                Username = user.UserName,
                IsAuthenticated = true,
                Roles = new List<string> { "User" },
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
            };
        }
        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim(ClaimTypes.Role, role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
        
        public async Task<AuthResponse> LoginAsync(UserLoginDto dto)
        {
            var authResponse = new AuthResponse();

            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null)
                throw new UnauthorizedException("Email or password is incorrect");

            var password = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!password)
                throw new UnauthorizedException("Email or password is incorrect");

            var jwtSecurityToken = await CreateJwtToken(user);

            authResponse.Email = user.Email;
            authResponse.IsAuthenticated = true;
            authResponse.Username = user.UserName;
            authResponse.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            var roleList = await _userManager.GetRolesAsync(user);
            authResponse.Roles = roleList.ToList();

            if (user.RefreshTokens != null && user.RefreshTokens.Any(t => t.IsActive))
            {
                var activeRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);

                authResponse.RefreshToken = activeRefreshToken.Token;
                authResponse.RefreshTokenExpiration = activeRefreshToken.ExpiresOn;
            }
            else
            {
                var refreshToken = GenerateRefreshToken();

                authResponse.RefreshToken = refreshToken.Token;
                authResponse.RefreshTokenExpiration = refreshToken.ExpiresOn;

                user.RefreshTokens.Add(refreshToken);
                await _userManager.UpdateAsync(user);
            }

            return authResponse;
        }

        public async Task AddRoleAsync(AddUserToRoleRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user is null)
                throw new NotFoundException("User not found", request.UserId);

            if (!await _roleManager.RoleExistsAsync(request.Role))
                throw new BadRequestException("Role does not exist");

            if (await _userManager.IsInRoleAsync(user, request.Role))
               throw new BadRequestException("User already assigned to this role");

            var result = await _userManager.AddToRoleAsync(user, request.Role);

            if (!result.Succeeded)
                throw new ApplicationException("Failed to assign role");

        }

        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new Byte[32];

            RandomNumberGenerator.Fill(randomNumber);

            return new RefreshToken()
            {
                Token = Convert.ToBase64String(randomNumber),
                CreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(10)
            };
        }

        public async Task<AuthResponse> RefreshTokenAsync(string token)
        {
            var authResponse = new AuthResponse();

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.Token == token));

            if (user is null)
                throw new UnauthorizedException("Invalid refresh token");

            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                throw new UnauthorizedException("Invalid refresh token");

            refreshToken.RevokedOn = DateTime.UtcNow;

            var newRefreshToken = GenerateRefreshToken();

            user.RefreshTokens.Add(newRefreshToken);

            await _userManager.UpdateAsync(user);

            var jwtSecurityToken = await CreateJwtToken(user);

            authResponse.Email = user.Email;
            authResponse.Username = user.UserName;
            authResponse.IsAuthenticated = true;
            authResponse.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            var roles = await _userManager.GetRolesAsync(user);
            authResponse.Roles = roles.ToList();
            authResponse.RefreshToken = newRefreshToken.Token;
            authResponse.RefreshTokenExpiration = newRefreshToken.ExpiresOn;

            return authResponse;
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

            if (user is null)
                throw new NotFoundException("User", token);

            var refreshToken = user.RefreshTokens.Single(t => t.Token == token);

            if (!refreshToken.IsActive)
                return false;

            refreshToken.RevokedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return true;
        }


    }
}
