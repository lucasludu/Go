using Application.Features._payments.Commands.ProcessPaymentCommands;
using Application.Features._trip.Commands.AcceptTripCommands;
using Application.Features._trip.Commands.AddTripPointCommands;
using Application.Features._trip.Commands.CancelTripCommands;
using Application.Features._trip.Commands.CompleteTripCommands;
using Application.Features._trip.Commands.RateDriverCommands;
using Application.Features._trip.Commands.RequestTripCommands;
using Application.Features._trip.Commands.StartTripCommands;
using Application.Features._trip.Queries.GetTripByIdQueries;
using Application.Features._trip.Queries.GetTripRouteQueries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Models.Request._trip;

namespace WebApi.Controllers.V1._trip
{
    [ApiVersion("1.0")]
    public class TripController : BaseApiController
    {
        /// <summary>
        /// Solicitar viaje (pasajero)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> RequestTrip([FromBody] TripRequest request)
        {
            var result = await Mediator.Send(new RequestTripCommand(request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest();
        }

        /// <summary>
        /// Obtener los detalles del viaje
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTripById(Guid id)
        {
            var result = await Mediator.Send(new GetTripByIdQuery(id));

            return result.Succeeded
                ? result.Data != null 
                    ? Ok(result)
                    : NoContent()
                : BadRequest();
        }

        /// <summary>
        /// Conductor acepta el viaje
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPatch("{id}/accept")]
        public async Task<IActionResult> AcceptTrip(Guid id, [FromBody] AcceptTripRequest request)
        {
            var result = await Mediator.Send(new AcceptTripCommand(request));
            
            return (id != request.TripId) 
                ? BadRequest()
                : Ok(result);
        }

        /// <summary>
        /// Inicia el viaje (Pasajero a bordo)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPatch("{id}/start")]
        public async Task<IActionResult> StartTrip(Guid id)
        {
            var result = await Mediator.Send(new StartTripCommand(id));

            return result.Succeeded 
                ? Ok(result)
                : BadRequest();
        }

        /// <summary>
        /// Finaliza el viaje y cobra
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPatch("{id}/complete")]
        public async Task<IActionResult> CompleteTrip([FromBody] CompleteTripRequest request)
        {
            var result = await Mediator.Send(new CompleteTripCommand(request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest();
        }

        /// <summary>
        /// Cancela el viaje
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelTrip(Guid id)
        {
            var result = await Mediator.Send(new CancelTripCommand(id));

            return result.Succeeded
                ? Ok(result)
                : BadRequest();
        }

        /// <summary>
        /// Envia la ubicación por GPS (Este endpoint será llamado cada 5-10 segundos por la App del Conductor)
        /// El endpoint para TripPoint
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("{id}/track")]
        public async Task<IActionResult> AddTripPoint([FromQuery] AddTripRequest requeset)
        {
            var result = await Mediator.Send(new AddTripPointCommand(requeset));

            return result.Succeeded
                 ? Ok(result)
                 : BadRequest();
        }

        /// <summary>
        /// Obtiene el trazado / mapa del viaje
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}/route")]
        public async Task<IActionResult> GetTripRoute(Guid id)
        {
            var result = await Mediator.Send(new GetTripRouteQuery(id));

            return result.Succeeded
                ? Ok(result)
                : BadRequest();
        }

        /// <summary>
        /// Califica el conductor
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("{id}/rate")]
        public async Task<IActionResult> RateDriver(Guid id, RateDriverCommand command)
        {
            if (id != command.TripId) return BadRequest();
            return Ok(await Mediator.Send(command));
        }

        /// <summary>
        /// Procesa el pago
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("{id}/pay")]
        public async Task<IActionResult> PayTrip(Guid id, ProcessPaymentCommand command)
        {
            if (id != command.TripId) return BadRequest();
            return Ok(await Mediator.Send(command));
        }

    }
}
