using Microsoft.EntityFrameworkCore;
using ClickSambo.API.Models;

namespace ClickSambo.API.Data
{
    public class AppDbContext : DbContext
    {
        // Tasarım anında aracın hata vermemesi için boş bir constructor ekliyoruz
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}