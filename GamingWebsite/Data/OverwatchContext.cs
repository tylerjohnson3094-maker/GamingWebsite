using GamingWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace GamingWebsite.Data
{
    public class OverwatchContext : DbContext
    {
        public OverwatchContext(DbContextOptions<OverwatchContext> options)
            : base(options)
        {
        }

        public DbSet<Hero> Heroes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hero>().HasData(HeroSeedData.GetHeroes());
        }
    }
}