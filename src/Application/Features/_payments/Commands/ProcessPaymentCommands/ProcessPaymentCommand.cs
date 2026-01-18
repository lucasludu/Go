using Application.Wrappers;
using Domain.Enums;
using MediatR;

namespace Application.Features._payments.Commands.ProcessPaymentCommands
{
    /// <summary>
    /// Request: ID del Viaje y Método de Pago (el monto lo sacamos del viaje)
    /// </summary>
    /// <param name="TripId"></param>
    /// <param name="Method"></param>
    public record ProcessPaymentCommand(Guid TripId, PaymentMethod Method) : IRequest<Response<Guid>>;
}
