using Asp.Versioning;
using MassTransit;
using Messaging;

namespace WebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddApiVersioningExtension(this IServiceCollection services)
        {
            services.AddApiVersioning(config =>
            {
                config.DefaultApiVersion = new ApiVersion(1, 0);
                config.AssumeDefaultVersionWhenUnspecified = true;
                config.ReportApiVersions = true;
            });
        }

        public static void AddInfrastructureExtensions(this IServiceCollection services, IConfiguration configuration)
        {
            #region REDIS
            var redisConnection = configuration.GetConnectionString("Redis") ?? "localhost:6379";
            services.AddStackExchangeRedisCache(ops =>
            {
                ops.Configuration = redisConnection;
                ops.InstanceName = "Drivers_";
            });
            #endregion

            #region RABBITMQ
            services.AddMassTransit(x =>
            {
                // 1. Registrar el Consumer
                x.AddConsumer<TripNotificationConsumer>();

                // 2. Configurar RabbitMQ
                x.UsingRabbitMq((context, cfg) =>
                {
                    // La conexión (cambia localhost por tu IP si es necesario)
                    cfg.Host("localhost", "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });

                    // Esto crea automáticamente los Exchanges y Queues según los consumers registrados
                    cfg.ConfigureEndpoints(context);
                });
            });
            #endregion
        }
    }
}