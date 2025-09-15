namespace CustomerLeadImageService.Application.Images
{
    public class ImageResponse
    {
        public int Id { get; set; }
        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = null!;
        public string Base64Data { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
