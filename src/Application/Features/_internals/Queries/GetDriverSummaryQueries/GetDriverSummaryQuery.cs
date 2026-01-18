using Application.Interfaces;
using Application.Wrappers;
using MediatR;
using Models.Request._driver;

namespace Application.Features._internals.Queries.GetDriverSummaryQueries
{
    public record GetDriverSummaryQuery(Guid id) : IRequest<Response<DriverSummaryResponse>>;

    public record GetDriverSummaryQueryHandler : IRequestHandler<GetDriverSummaryQuery, Response<DriverSummaryResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetDriverSummaryQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<Response<DriverSummaryResponse>> Handle(GetDriverSummaryQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
