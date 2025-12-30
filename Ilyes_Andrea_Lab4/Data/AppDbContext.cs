using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Ilyes_Andrea_Lab4.Models;

namespace Ilyes_Andrea_Lab4.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        :base(options)
        {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }

    }
}
