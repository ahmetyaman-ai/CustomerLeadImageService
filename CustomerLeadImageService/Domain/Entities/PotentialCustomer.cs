namespace CustomerLeadImageService.Domain.Entities
{
    /// <summary>
    /// A person or company that is not yet a real customer, but merely a potential customer.
    /// </summary>
    public class PotentialCustomer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; }
        public string Notes { get; set; }
        public string Source { get; set; }
        public ICollection<ProfileImage> Images { get; set; } = new List<ProfileImage>();
    }
}
