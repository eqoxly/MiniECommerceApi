using Microsoft.EntityFrameworkCore;
using MiniECommerceApi.Models;
using System.Security.Cryptography.X509Certificates;

namespace MiniECommerceApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
         public DbSet<Product> Products { get; set; }
         public DbSet<Category> Categories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
