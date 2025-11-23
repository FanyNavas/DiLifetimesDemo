using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SingletonsController : ControllerBase
    {
        private readonly SingletonService _singleton;

        public SingletonsController(SingletonService singleton)
        {
            _singleton = singleton;
        }

        [HttpGet("safe-scoped")]
        public IActionResult SafeScoped()
        {
            var scopedId = _singleton.GetScopedFromSingleton();

            return Ok(new
            {
                scopedFromSingleton = scopedId
            });
        }
    }
}
