namespace CustomerLeadImageService.Application.Images
{
    /// <summary>
    /// Represents a single image (comes with a list for multiple uploads)
    /// </summary>
    public class SingleImageDto
    {
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = "image/jpeg";
        public string Base64Data { get; set; } = null!;
    }

    /// <summary>
    /// Multiple upload request
    /// </summary>
    public class ImageUploadRequest
    {
        public List<SingleImageDto> Images { get; set; } = new();
    }
}
