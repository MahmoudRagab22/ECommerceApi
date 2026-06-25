namespace ECommerce.Application.DTOs.Auth
{
    public class AddUserToRoleRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
