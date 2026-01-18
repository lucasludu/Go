using Application.Features._drivers.Commands.CreateDriverCommands;
using Application.Features._drivers.Commands.DeactivateDriverCommands;
using Application.Features._drivers.Commands.SetDriverApprovalStatusCommands;
using Application.Features._drivers.Commands.SetDriverAvailabilityCommands;
using Application.Features._drivers.Commands.UpdateDriverLocationCommands;
using Application.Features._drivers.Commands.UpdateDriverProfileCommands;
using Application.Features._drivers.Queries.GetDriverByIdQueries;
using Application.Features._drivers.Queries.GetMyDriverProfileQueries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Models.Request._driver;

namespace WebApi.Controllers.V1._driver
{
    [ApiVersion("1.0")]
    public class DriverController : BaseApiController
    {

        /// <summary>
        /// Get driver by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDriverById(Guid id)
        {
            var result = await Mediator.Send(new GetDriverByIdQuery(id));
          
            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        [HttpGet("me")]
        public async Task<IActionResult> GetMyDriverProfile()
        {
            var result = await Mediator.Send(new GetMyDriverProfileQuery());
            
            return result.Succeeded
                 ? Ok(result)
                 : BadRequest(result);
        }


        /// <summary>
        /// Register a new user driver
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> RegisterDriver([FromBody] CreateDriverRequest request)
        {
            var result = await Mediator.Send(new CreateDriverCommand(request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Modify driver profile
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateDriverProfile(Guid id, [FromBody] UpdateDriverRequest request)
        {
            var result = await Mediator.Send(new UpdateDriverProfileCommand(id, request));
           
            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Update driver availability
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isAvailability"></param>
        /// <returns></returns>
        [HttpPatch("{id}/availability")]
        public async Task<IActionResult> SetAvailability(Guid id, [FromBody] DriverAvailabilityRequest isAvailability)
        {
            var result = await Mediator.Send(new SetDriverAvailabilityCommand(id, isAvailability));

            return result.Succeeded 
                ? Ok(result) 
                : BadRequest(result);
        }


        /// <summary>
        /// Set driver approval
        /// </summary>
        /// <param name="id"></param>
        /// <param name="approvalRequest"></param>
        /// <returns></returns>
        [HttpPatch("{id}/approval")]
        public async Task<IActionResult> SetDriverApprovalStatus(Guid id, [FromBody] DriverApprovalRequest approvalRequest)
        {
            var result = await Mediator.Send(new SetDriverApprovalStatusCommand(id, approvalRequest));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Updates the current location of the specified driver.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPatch("{id}/location")]
        public async Task<IActionResult> UpdateDriverLocation(Guid id, [FromBody] UpdateDriverLocationRequest request)
        {
            var result = await Mediator.Send(new UpdateDriverLocationCommand(id, request));
          
            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Deactivate a driver
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeactivateDriver(Guid id)
        {
            var result = await Mediator.Send(new DeactivateDriverCommand(id));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }

    }
}
