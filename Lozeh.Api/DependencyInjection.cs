using Lozeh.Application;
using Lozeh.Infrastructure;

namespace Lozeh.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApi(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddAuthentication();
            services.AddAuthorization();
            services.AddAntiforgery();
            services.AddOpenApi();
            services.AddProblemDetails();

            services.AddApplication().AddInfrastructure();

            return services;
        }
    }
}