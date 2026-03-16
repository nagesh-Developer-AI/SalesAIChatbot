using Microsoft.EntityFrameworkCore;
using SalesAIChatbot.Models;

namespace SalesAIChatbot.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<SalesData> Sales { get; set; }
    }
}