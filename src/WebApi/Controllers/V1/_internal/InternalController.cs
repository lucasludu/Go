using Application.Features._internals.Queries.GetAvailableDriversQueries;
using Application.Features._internals.Queries.GetDriverSummaryQueries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.V1._internal
{
    [ApiVersion("1.0")]
    public class InternalController : BaseApiController
    {
        /// <summary>
        /// Obtener drivers disponibles cerca de una ubicación
        /// </summary>
        [HttpGet("drivers/available")]
        public async Task<IActionResult> GetAvailableDrivers([FromQuery] double lat, [FromQuery] double lng, [FromQuery] double radius)
        {
            var result = await Mediator.Send(new GetAvailableDriversQuery(lat, lng, radius));
            return result.Succeeded 
                ? Ok(result) 
                : BadRequest(result);
        }


        /// <summary>
        /// Obtener resumen consolidado de un driver
        /// </summary>
        [HttpGet("drivers/{id}/summary")]
        public async Task<IActionResult> GetDriverSummary(Guid id)
        {
            var result = await Mediator.Send(new GetDriverSummaryQuery(id));
            return result.Succeeded 
                ? Ok(result) 
                : NotFound(result);
        }
    }
}
