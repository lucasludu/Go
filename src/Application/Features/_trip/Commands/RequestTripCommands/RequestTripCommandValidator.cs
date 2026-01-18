using FluentValidation;
using Models.Request._trip;

namespace Application.Features._trip.Commands.RequestTripCommands
{
    public class RequestTripCommandValidator : AbstractValidator<RequestTripCommand>
    {
        public RequestTripCommandValidator()
        {
            // 1. Validar el ID del Pasajero
            RuleFor(x => x.Request.PassengerId)
                .NotEmpty().WithMessage("El ID del pasajero es obligatorio.");

            // 2. Validar Precio
            RuleFor(x => x.Request.EstimatedPrice)
                .GreaterThan(0).WithMessage("El precio estimado debe ser mayor a 0.");

            // 3. Validar Origen (Usando el validador hijo)
            RuleFor(x => x.Request.Origin)
                .NotNull().WithMessage("La ubicación de origen es obligatoria.")
                .SetValidator(new TripLocationRequestValidator());

            // 4. Validar Destino (Usando el validador hijo)
            RuleFor(x => x.Request.Destination)
                .NotNull().WithMessage("La ubicación de destino es obligatoria.")
                .SetValidator(new TripLocationRequestValidator());

            // 5. Validación Cruzada: Origen != Destino
            // Esta regla personalizada asegura que no pidas un viaje a donde ya estás
            RuleFor(x => x.Request)
                .Must(HaveDifferentLocations)
                .WithMessage("El destino no puede ser igual al punto de origen.")
                .When(x => x.Request.Origin != null && x.Request.Destination != null);
        }

        // Método auxiliar para comparar coordenadas
        private bool HaveDifferentLocations(TripRequest req)
        {
            // Usamos una pequeña tolerancia para evitar errores de precisión flotante
            double tolerance = 0.0001;

            bool sameLat = Math.Abs(req.Origin.Latitude - req.Destination.Latitude) < tolerance;
            bool sameLng = Math.Abs(req.Origin.Longitude - req.Destination.Longitude) < tolerance;

            // Retorna true si son diferentes (pasa la validación)
            return !(sameLat && sameLng);
        }
    }



    // --- VALIDADOR HIJO (Reutilizable) ---
    // Valida que las coordenadas sean geográficamente posibles
    public class TripLocationRequestValidator : AbstractValidator<TripLocationRequest>
    {
        public TripLocationRequestValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("La latitud debe estar entre -90 y 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("La longitud debe estar entre -180 y 180.");

            RuleFor(x => x.Address)
                .MaximumLength(200).WithMessage("La dirección no puede superar los 200 caracteres.")
                .When(x => !string.IsNullOrEmpty(x.Address));
        }
    }
}
