using Media.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Media.Dal
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Project> Projects { get; set; }
    }
}
