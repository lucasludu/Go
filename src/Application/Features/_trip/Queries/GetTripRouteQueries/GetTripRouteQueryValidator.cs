using FluentValidation;

namespace Application.Features._trip.Queries.GetTripRouteQueries
{
    public class GetTripRouteQueryValidator : AbstractValidator<GetTripRouteQuery>
    {
        public GetTripRouteQueryValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");
        }
    }
}
