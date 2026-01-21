using Microsoft.EntityFrameworkCore;
using LabTrack.Models;

namespace LabTrack.Data
{
    public class LabDbContext : DbContext
    {
        public DbSet<Experiment> Experiments {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=labtrack.db");
        }
    }
}
