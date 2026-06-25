using System.Net;

namespace ECommerce.Shared.Exceptions
{
    public sealed class ForbiddenException(string message) : AppException(message, HttpStatusCode.Forbidden)
    {

    }
}
