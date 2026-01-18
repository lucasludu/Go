using FluentValidation;

namespace Application.Features._drivers.Commands.UpdateDriverLocationCommands
{
    public class UpdateDriverLocationCommandValidator : AbstractValidator<UpdateDriverLocationCommand>
    {
        public UpdateDriverLocationCommandValidator()
        {
            RuleFor(x => x.request.Latitude)
                .InclusiveBetween(-90, 90);

            RuleFor(x => x.request.Longitude)
                .InclusiveBetween(-180, 180);

            // Validación nueva
            RuleFor(x => x.request.Address)
                .NotEmpty().WithMessage("La dirección es obligatoria.")
                .MaximumLength(200).WithMessage("La dirección es muy larga.");
        }
    }
}
