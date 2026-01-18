using Application.DTOs.Messages;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Messaging
{
    public class TripNotificationConsumer : IConsumer<TripAcceptedMessage>
    {
        private readonly ILogger<TripNotificationConsumer> _logger;

        public TripNotificationConsumer(ILogger<TripNotificationConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<TripAcceptedMessage> context)
        {
            var message = context.Message;

            // Lógica simulada de envío de notificación
            _logger.LogInformation($"[RabbitMQ] ¡Evento Recibido! El Driver {message.DriverId} aceptó el viaje {message.TripId}.");
            _logger.LogInformation($"[NotificationService] Enviando Push Notification al Pasajero {message.PassengerId}...");

            await Task.Delay(1000); // Simulando envío de email/push

            _logger.LogInformation("[RabbitMQ] Notificación procesada exitosamente.");
        }
    }
}