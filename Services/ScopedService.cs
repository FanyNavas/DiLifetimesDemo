namespace DiLifetimesDemo.Services
{
    public class ScopedService : IGuidService
    {
        public Guid Id { get; }

        public ScopedService()
         {
            Id = Guid.NewGuid();
         }
    }
}
