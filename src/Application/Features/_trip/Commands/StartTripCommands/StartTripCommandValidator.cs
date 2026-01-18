using FluentValidation;

namespace Application.Features._trip.Commands.StartTripCommands
{
    public class StartTripCommandValidator : AbstractValidator<StartTripCommand>
    {
        public StartTripCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");
        }
    }
}
