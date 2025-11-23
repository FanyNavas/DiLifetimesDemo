using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/diagnostics")]
    public class LifetimesController : ControllerBase
    {
        private readonly TransientService _transient1;
        private readonly TransientService _transient2;
        private readonly ScopedService _scoped1;
        private readonly ScopedService _scoped2;
        private readonly SingletonService _singleton1;
        private readonly SingletonService _singleton2;

        public LifetimesController(
            TransientService transient1,
            TransientService transient2,
            ScopedService scoped1,
            ScopedService scoped2,
            SingletonService singleton1,
            SingletonService singleton2)
        {
            _transient1 = transient1;
            _transient2 = transient2;
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _singleton1 = singleton1;
            _singleton2 = singleton2;
        }

        // GET /api/diagnostics/lifetimes
        [HttpGet("lifetimes")]
        public IActionResult GetLifetimes()
        {
            return Ok(new
            {
                transient1 = _transient1.Id,
                transient2 = _transient2.Id,
                scoped1 = _scoped1.Id,
                scoped2 = _scoped2.Id,
                singleton1 = _singleton1.Id,
                singleton2 = _singleton2.Id
            });
        }
    }
}


