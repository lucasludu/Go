using FluentValidation;

namespace Application.Features._trip.Commands.CompleteTripCommands
{
    public class CompleteTripCommandValidator : AbstractValidator<CompleteTripCommand>
    {
        public CompleteTripCommandValidator()
        {
            RuleFor(x => x.Request.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");

            RuleFor(x => x.Request.FinalPrice)
                .GreaterThanOrEqualTo(0).WithMessage("El precio final no puede ser negativo.");
            // O .GreaterThan(0) si no permites viajes gratis.
        }
    }
}
