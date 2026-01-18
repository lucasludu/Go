using FluentValidation;

namespace Application.Features._trip.Commands.CancelTripCommands
{
    public class CancelTripCommandValidator : AbstractValidator<CancelTripCommand>
    {
        public CancelTripCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");
        }
    }
}
