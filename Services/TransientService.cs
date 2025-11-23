namespace DiLifetimesDemo.Services
{
    public class TransientService : IGuidService
    {
        public Guid Id { get; }

        public TransientService()
        {
            Id = Guid.NewGuid();
        }
    }
}

