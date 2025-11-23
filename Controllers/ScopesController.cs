using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;
using Microsoft.Extensions.DependencyInjection;



namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScopesController : ControllerBase
    {
        private readonly IGuidService _scopedFromRequest;
        private readonly IServiceScopeFactory _scopeFactory;

        public ScopesController(
            IGuidService scopedFromRequest,
            IServiceScopeFactory scopeFactory)
        {
            _scopedFromRequest = scopedFromRequest;
            _scopeFactory = scopeFactory;
        }

        [HttpGet("compare")]
        public IActionResult Compare()
        {
            using var scope = _scopeFactory.CreateScope();
            var scopedFromManualScope = scope.ServiceProvider
                                             .GetRequiredService<IGuidService>();

            var result = new
            {
                ScopedFromRequest = _scopedFromRequest.Id,
                ScopedFromManualScope = scopedFromManualScope.Id
            };

            return Ok(result);
        }
    }
}

