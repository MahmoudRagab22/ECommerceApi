using System.Net;

namespace ECommerce.Shared.Exceptions
{
    public sealed class UnauthorizedException(string message) : AppException(message, HttpStatusCode.Unauthorized)
    {

    }
}
