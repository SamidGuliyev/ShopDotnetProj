namespace WebApi.Infrastructure;

public static class Extensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            services.AddScoped<ITokenProvider, TokenProvider>();
            return services;
        }
    }
}