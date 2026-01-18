using FluentValidation;

namespace Application.Features._trip.Commands.AcceptTripCommands
{
    public class AcceptTripCommandValidator : AbstractValidator<AcceptTripCommand>
    {
        public AcceptTripCommandValidator()
        {
            RuleFor(x => x.request.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");

            RuleFor(x => x.request.DriverId)
                .NotEmpty().WithMessage("El ID del conductor es obligatorio.");
        }
    }
}
