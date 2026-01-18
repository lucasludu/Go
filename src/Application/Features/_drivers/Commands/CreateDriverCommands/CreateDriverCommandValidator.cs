using FluentValidation;
using Models.Request._document;
using Models.Request._vehicle;

namespace Application.Features._drivers.Commands.CreateDriverCommands
{
    public class CreateDriverCommandValidator : AbstractValidator<CreateDriverCommand>
    {
        public CreateDriverCommandValidator()
        {
            RuleFor(x => x.Request.Driver.FullName)
                .NotEmpty().WithMessage("El nombre completo es obligatorio.")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

            RuleFor(x => x.Request.Driver.Email)
                .NotEmpty().WithMessage("El nombre correo es obligatorio.")
                .EmailAddress().WithMessage("El email no tiene el formato válido.");

            RuleFor(x => x.Request.Driver.PhoneNumber)
                .NotEmpty().WithMessage("El teléfono es obligatorio.")
                .Matches(@"^\+?\d{7,15}$").WithMessage("El télefono debe tener entre 7 y 15 dígitos.");

            // Validación de vehiculos
            RuleForEach(x => x.Request.Vehicles)
                .SetValidator(new VehicleRequestValidator());

            // Validación de documentos
            RuleForEach(x => x.Request.Documents)
                .SetValidator(new DriverDocumentRequestValidator());

        }
    }

    public class VehicleRequestValidator : AbstractValidator<VehicleRequest>
    {
        public VehicleRequestValidator()
        {
            RuleFor(v => v.Brand)
                .NotEmpty().WithMessage("La marca es obligatoria.");

            RuleFor(v => v.Model)
                .NotEmpty().WithMessage("El modelo es obligatorio.");

            RuleFor(v => v.Year)
                .InclusiveBetween(1980, DateTime.UtcNow.Year + 1)
                .WithMessage("El año del vehículo no es válido.");

            RuleFor(v => v.Plate)
                .NotEmpty().WithMessage("La patente es obligatoria.");

            RuleFor(v => v.Color)
                .NotEmpty().WithMessage("El color es obligatorio.");
        }
    }

    public class DriverDocumentRequestValidator : AbstractValidator<DriverDocumentRequest>
    {
        public DriverDocumentRequestValidator()
        {
            RuleFor(d => d.Type)
                .IsInEnum().WithMessage("El tipo de documento no es válido.");

            RuleFor(d => d.Number)
                .NotEmpty().WithMessage("El número del documento es obligatorio.");

            RuleFor(d => d.ExpirationDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("La fecha de vencimiento debe ser futura.");
        }
    }

}
