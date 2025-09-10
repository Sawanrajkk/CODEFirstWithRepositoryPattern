
using Microsoft.EntityFrameworkCore;
using WebAPIRepo.Models;

namespace WebAPIRepo.Data
{
    public class CustomerDbContext:DbContext
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext>options):base(options)
        {
            
        }
        public DbSet<Customer> Customers { get; set; }
    }
}
