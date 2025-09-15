namespace CustomerLeadImageService.Domain.Entities
{
    /// <summary>
    /// Image object common to both Customer and Potential Customer.
    /// </summary>
    public class ProfileImage
    {
        public int Id { get; set; }
        public ImageOwnerType OwnerType { get; set; }
        public int OwnerId { get; set; }          // Customer.Id veya Lead.Id

        public string FileName { get; set; } = null!;
        public string ContentType { get; set; } = "image/jpeg";
        public string Base64Data { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
