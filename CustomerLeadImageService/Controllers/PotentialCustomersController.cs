using CustomerLeadImageService.Application.Images;
using CustomerLeadImageService.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CustomerLeadImageService.Controllers
{
    [ApiController]
    [Route("api/potential-customers/{pcId:int}/images")]
    public class PotentialCustomersController : ControllerBase
    {
        private readonly IImageService _imageService;

        public PotentialCustomersController(IImageService imageService)
        {
            _imageService = imageService;
        }


        /// <summary>
        /// Upload images for a potential customer.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /api/potential-customers/1/images
        ///     {
        ///       "images": [
        ///         {
        ///           "fileName": "tiny.png",
        ///           "contentType": "image/png",
        ///           "base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg=="
        ///         }
        ///       ]
        ///     }
        /// </remarks>
        /// <param name="pcId">PotentialCustomer Id</param>
        /// <param name="request">Upload request body</param>

        [HttpPost]
        public async Task<IActionResult> Upload(
            int pcId,
            [FromBody] ImageUploadRequest request,
            CancellationToken ct)
        {
            var added = await _imageService.AddImagesAsync(
                ImageOwnerType.PotentialCustomer,
                pcId,
                request.Images,
                ct);

            return Ok(added);
        }


        /// <summary>
        /// List all images of a potential customer.
        /// </summary>
        /// <remarks>
        /// Sample response:
        ///
        ///     GET /api/potential-customers/1/images
        ///     [
        ///       {
        ///         "id": 1,
        ///         "fileName": "tiny.png",
        ///         "contentType": "image/png",
        ///         "base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg==",
        ///         "createdAt": "2025-09-15T20:13:14Z"
        ///       }
        ///     ]
        /// </remarks>
        /// <param name="pcId">PotentialCustomer Id</param>

        [HttpGet]
        public async Task<IActionResult> List(
            int pcId,
            CancellationToken ct)
        {
            var list = await _imageService.ListAsync(
                ImageOwnerType.PotentialCustomer,
                pcId,
                ct);

            return Ok(list);
        }


        /// <summary>
        /// Delete an image from a potential customer profile.
        /// </summary>
        /// <remarks>
        /// Example:
        ///
        ///     DELETE /api/potential-customers/1/images/1
        ///
        /// Response:
        ///     204 No Content
        /// </remarks>
        /// <param name="pcId">PotentialCustomer Id</param>
        /// <param name="imageId">Image Id</param>
        [HttpDelete("{imageId:int}")]
        public async Task<IActionResult> Delete(
            int pcId,
            int imageId,
            CancellationToken ct)
        {
            var ok = await _imageService.DeleteAsync(
                ImageOwnerType.PotentialCustomer,
                pcId,
                imageId,
                ct);

            return ok ? NoContent() : NotFound();
        }
    }
}
