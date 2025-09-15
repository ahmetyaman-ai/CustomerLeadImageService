namespace CustomerLeadImageService.Domain.Entities
{
    /// <summary>
    /// It represents the actual customers of the company who use this software.
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public ICollection<ProfileImage> Images { get; set; } = new List<ProfileImage>();
    }
}
