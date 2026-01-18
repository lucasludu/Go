using Application.Features._vehicles.Commands.AddVehicleToDriverCommands;
using Application.Features._vehicles.Queries.GetDriverVehiclesQueries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Models.Request._vehicle;

namespace WebApi.Controllers.V1._vehicle
{
    [ApiVersion("1.0")]
    public class VehicleController : BaseApiController
    {

        /// <summary>
        /// Obtiene todos los vehículos de un conductor específico
        /// </summary>
        [HttpGet("driver/{driverId}")]
        public async Task<IActionResult> GetVehiclesByDriver(Guid driverId)
        {
            var result = await Mediator.Send(new GetDriverVehiclesQuery(driverId));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }

        /// <summary>
        /// Agrega un vehículo a un conductor existente
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddVehicle(Guid driverId, [FromBody] VehicleRequest request)
        {
            var result = await Mediator.Send(new AddVehicleToDriverCommand(driverId, request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }
    }
}
