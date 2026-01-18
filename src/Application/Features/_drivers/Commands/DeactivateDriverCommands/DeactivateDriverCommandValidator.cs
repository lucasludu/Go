using FluentValidation;

namespace Application.Features._drivers.Commands.DeactivateDriverCommands
{
    public class DeactivateDriverCommandValidator : AbstractValidator<DeactivateDriverCommand>
    {
        public DeactivateDriverCommandValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty().WithMessage("El ID del conductor es obligatorio.");
        }
    }
}
