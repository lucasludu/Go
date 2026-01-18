using FluentValidation;

namespace Application.Features._trip.Commands.AddTripPointCommands
{
    public class AddTripPointCommandValidator : AbstractValidator<AddTripPointCommand>
    {
        public AddTripPointCommandValidator()
        {
            RuleFor(x => x.request.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");

            RuleFor(x => x.request.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("Latitud inválida (debe estar entre -90 y 90).");

            RuleFor(x => x.request.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("Longitud inválida (debe estar entre -180 y 180).");
        }
    }
}
