using Application.Wrappers;
using MediatR;

namespace Application.Features._trip.Commands.RateDriverCommands
{
    /// <summary>
    /// Request: ID del Viaje, Estrellas (1-5) y Comentario opcional
    /// </summary>
    /// <param name="TripId"></param>
    /// <param name="Stars"></param>
    /// <param name="Comment">Opc.</param>
    public record RateDriverCommand(Guid TripId, int Stars, string? Comment) : IRequest<Response<bool>>;
}
