using CustomerLeadImageService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CustomerLeadImageService.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<PotentialCustomer> PotentialCustomers => Set<PotentialCustomer>();
        public DbSet<ProfileImage> ProfileImages => Set<ProfileImage>();
    }
}
