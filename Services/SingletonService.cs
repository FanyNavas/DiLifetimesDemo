using Microsoft.Extensions.DependencyInjection;

namespace DiLifetimesDemo.Services
{
    public class SingletonService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly Guid _id = Guid.NewGuid();

        public SingletonService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public Guid Id => _id;

        // >>> ADD THIS METHOD <<<
        public Guid GetScopedFromSingleton()
        {
            using var scope = _scopeFactory.CreateScope();
            var scoped = scope.ServiceProvider.GetRequiredService<IGuidService>();
            return scoped.Id;
        }
    }
}

