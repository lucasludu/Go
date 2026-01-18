using FluentValidation;

namespace Application.Features._trip.Commands.RateDriverCommands
{
    public class RateDriverCommandValidator : AbstractValidator<RateDriverCommand>
    {
        public RateDriverCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty();

            RuleFor(x => x.Stars)
                .InclusiveBetween(1, 5)
                .WithMessage("La calificación debe ser entre 1 y 5 estrellas.");

            RuleFor(x => x.Comment)
                .MaximumLength(500)
                .WithMessage("El comentario no puede exceder los 500 caracteres.");
        }
    }
}
