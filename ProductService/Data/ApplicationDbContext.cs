using Microsoft.EntityFrameworkCore;
using ProductService.Models;
using System.Security.Cryptography.X509Certificates;

namespace ProductService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions
            <ApplicationDbContext> options) : base(options)
        {
            
        }
        public DbSet<Product> Products { get; set; }
    }
}
