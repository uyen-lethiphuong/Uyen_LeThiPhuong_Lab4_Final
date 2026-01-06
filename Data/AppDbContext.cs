using Microsoft.EntityFrameworkCore;
using Uyen_LeThiPhuong_Lab4.Models;

namespace Uyen_LeThiPhuong_Lab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PredictionHistory> PredictionHistories { get; set; } = null!;
    }
}
