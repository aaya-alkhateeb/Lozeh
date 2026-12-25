using Lozeh.Domain.Interfaces;
using Lozeh.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lozeh.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<Context>(options =>
            {
                //temporary connection string, should be moved to appsettings.json or environment variables

                options.UseSqlServer("Server=.;Database=LozehDb;Trusted_Connection=True;TrustServerCertificate=True;");
            });

            services.AddScoped<IPostRepository,PostRepository>();

            return services;
        }
    }
}