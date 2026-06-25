using System.Net;

namespace ECommerce.Shared.Exceptions
{
    public sealed class BadRequestException(string message) : AppException(message, HttpStatusCode.BadRequest)
    {

    }
}
