using Microsoft.AspNetCore.Identity;

namespace ECommerce.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    { 
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public Cart Cart { get; set; } = default!;
        public List<RefreshToken>? RefreshTokens { get; set; } = new();

    }
}
