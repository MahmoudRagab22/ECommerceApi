
namespace ECommerce.Api.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public abstract class VersionControllerBase : ControllerBase
    {
    }
}
