using FluentValidation;

namespace Application.Features._trip.Queries.GetTripByIdQueries
{
    public class GetTripByIdQueryValidator : AbstractValidator<GetTripByIdQuery>
    {
        public GetTripByIdQueryValidator()
        {
            RuleFor(x => x.id)
                .NotEmpty().WithMessage("El ID del viaje es obligatorio.");
        }
    }
}
