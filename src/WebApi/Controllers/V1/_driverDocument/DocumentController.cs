using Application.Features._documents.Commands.AddDriverDocumentCommands;
using Application.Features._documents.Commands.DeleteDriverDocumentCommands;
using Application.Features._documents.Commands.UploadDriverDocumentCommands;
using Application.Features._documents.Commands.VerifyDriverDocumentCommands;
using Application.Features._documents.Queries.GetDriverDocumentByIdQueries;
using Application.Features._documents.Queries.GetDriverDocumentsQueries;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Models.Request._document;

namespace WebApi.Controllers.V1._driverDocument
{
    [ApiVersion("1.0")]
    public class DocumentController : BaseApiController
    {

        /// <summary>
        /// Obtener todos los documentos de un conductor
        /// </summary>
        /// <param name="driverId"></param>
        /// <returns></returns>
        [HttpGet("{driverId}/documents")]
        public async Task<IActionResult> GetDriverDocuments(Guid driverId)
        {
            var result = await Mediator.Send(new GetDriverDocumentsQuery(driverId));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }

        /// <summary>
        /// Obtener documento específico de un conductor
        /// </summary>
        /// <param name="driverId"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpGet("{driverId}/documents/{documentId}")]
        public async Task<IActionResult> GetDriverDocument(Guid driverId, Guid documentId)
        {
            var result = await Mediator.Send(new GetDriverDocumentByIdQuery(driverId, documentId));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Agregar un documento nuevo a un conductor
        /// </summary>
        /// <param name="driverId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("{driverId}/documents")]
        public async Task<IActionResult> AddDriverDocument(Guid driverId, [FromBody] DriverDocumentRequest request)
        {
            var result = await Mediator.Send(new AddDriverDocumentCommand(driverId, request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Actualiza un documento existente
        /// </summary>
        /// <param name="driverId"></param>
        /// <param name="documentId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPatch("{driverId}/documents/{documentId}")]
        public async Task<IActionResult> UpdateDriverDocument(Guid driverId, Guid documentId, [FromBody] UpdateDriverDocumentRequest request)
        {
            var result = await Mediator.Send(new UpdateDriverDocumentCommand(driverId, documentId, request));

            return result.Succeeded
                ? Ok(result)
                : BadRequest(result);
        }


        /// <summary>
        /// Verifica un documento (ejemplo: aprobado por admin)
        /// </summary>
        /// <param name="driverId"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpPatch("drivers/{driverId}/documents/{documentId}/verify")]
        public async Task<IActionResult> VerifyDriverDocument(Guid driverId, Guid documentId)
        {
            var result = await Mediator.Send(new VerifyDriverDocumentCommand(driverId, documentId));
            return Ok(result);
        }


        /// <summary>
        /// Elimina el documento de un driver.
        /// </summary>
        /// <param name="driverId"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpDelete("drivers/{driverId}/documents/{documentId}")]
        public async Task<IActionResult> DeleteDriverDocument(Guid driverId, Guid documentId)
        {
            var result = await Mediator.Send(new DeleteDriverDocumentCommand(driverId, documentId));
            return Ok(result);
        }

    }
}
