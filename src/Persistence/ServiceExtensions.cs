using Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Contexts;
using Persistence.Interceptors;
using Persistence.Repositories;
using Persistence.UOW;

namespace Persistence
{
    public static class ServiceExtensions
    {
        public static void AddPersistenceInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<AuditableEntityInterceptor>();

            #region BASE DE DATOS
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                var auditableInterceptor = sp.GetService<AuditableEntityInterceptor>();
                var connectionString = configuration.GetConnectionString("DridersDatabase");

                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    // 👇 ESTA ES LA LÍNEA MÁGICA
                    // Si la DB falla, reintenta hasta 3 veces (esperando un poco entre cada intento)
                    // antes de lanzar error.
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(3),
                        errorNumbersToAdd: null);
                })
                .AddInterceptors(auditableInterceptor);
            });
            #endregion

            #region Repositories
            services.AddTransient(typeof(IRepositoryAsync<>), typeof(RepositoryAsync<>));
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            #endregion

        }
    }
}
