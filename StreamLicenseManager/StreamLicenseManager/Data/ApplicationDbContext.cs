using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StreamLicenseManager.Models;

namespace StreamLicenseManager.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options)
        {
        }
        public DbSet<Customer> Customer { get; set; } 
        public DbSet<SoftwareProduct> SoftwareProduct { get; set; } 
        public DbSet<StreamsLicense> StreamsLicense { get; set; } 
        public DbSet<StreamsLicenseRecord> StreamsLicenseRecord { get; set; } 

    }
}


