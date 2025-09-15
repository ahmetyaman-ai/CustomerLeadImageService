using CustomerLeadImageService.Application.Images;
using CustomerLeadImageService.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CustomerLeadImageService.Controllers
{
    [ApiController]
    [Route("api/customers/{customerId:int}/images")]
    public class CustomersController : ControllerBase
    {
        private readonly IImageService _imageService;

        public CustomersController(IImageService imageService)
        {
            _imageService = imageService;
        }

        /// <summary>
        /// Upload images for a customer.
        /// </summary>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST /api/customers/1/images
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
        /// <param name="customerId">Customer Id</param>
        /// <param name="request">Upload request body</param>
        [HttpPost]
        public async Task<IActionResult> Upload(
            int customerId,
            [FromBody] ImageUploadRequest request,
            CancellationToken ct)
        {
            var added = await _imageService.AddImagesAsync(
                ImageOwnerType.Customer,
                customerId,
                request.Images,
                ct);

            return Ok(added);
        }


        /// <summary>
        /// List all images of a customer.
        /// </summary>
        /// <remarks>
        /// Sample response:
        ///
        ///     GET /api/customers/1/images
        ///     [
        ///       {
        ///         "id": 1,
        ///         "fileName": "tiny.png",
        ///         "contentType": "image/png",
        ///         "base64Data": "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGMAAQAABQABDQottwAAAABJRU5ErkJggg==",
        ///         "createdAt": "2025-09-15T20:13:14.823684Z"
        ///       }
        ///     ]
        /// </remarks>
        /// <param name="customerId">Customer Id</param>
        [HttpGet]
        public async Task<IActionResult> List(
            int customerId,
            CancellationToken ct)
        {
            var list = await _imageService.ListAsync(
                ImageOwnerType.Customer,
                customerId,
                ct);

            return Ok(list);
        }




        /// <summary>
        /// Delete an image from a customer profile.
        /// </summary>
        /// <remarks>
        /// Example:
        ///
        ///     DELETE /api/customers/1/images/1
        ///
        /// Response:
        ///     204 No Content
        /// </remarks>
        /// <param name="customerId">Customer Id</param>
        /// <param name="imageId">Image Id</param>
        [HttpDelete("{imageId:int}")]
        public async Task<IActionResult> Delete(
            int customerId,
            int imageId,
            CancellationToken ct)
        {
            var ok = await _imageService.DeleteAsync(
                ImageOwnerType.Customer,
                customerId,
                imageId,
                ct);

            return ok ? NoContent() : NotFound();
        }
    }
}
