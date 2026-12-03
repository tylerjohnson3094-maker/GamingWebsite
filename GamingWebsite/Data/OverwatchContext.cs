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

            modelBuilder.Entity<Hero>().HasData(
                new Hero
                {
                    Id = 1,
                    Name = "Ana",
                    Role = "Support",
                    Difficulty = 4,
                    IsMyMain = true,
                    Description = "Long-range healer with a biotic rifle, sleep dart and Biotic Grenade."
                },
                new Hero
                {
                    Id = 2,
                    Name = "Brigitte",
                    Role = "Support",
                    Difficulty = 3,
                    IsMyMain = true,
                    Description = "Frontline support with a flail, shield, Repair Packs and team-wide armor."
                },
                new Hero
                {
                    Id = 3,
                    Name = "Mercy",
                    Role = "Support",
                    Difficulty = 2,
                    IsMyMain = false,
                    Description = "Flying healer who heals or boosts damage with her Caduceus Staff."
                },
                new Hero
                {
                    Id = 4,
                    Name = "Lucio",
                    Role = "Support",
                    Difficulty = 3,
                    IsMyMain = false,
                    Description = "Speedy wall-riding support who heals and speed-boosts with music."
                },
                new Hero
                {
                    Id = 5,
                    Name = "Kiriko",
                    Role = "Support",
                    Difficulty = 4,
                    IsMyMain = false,
                    Description = "Ninja healer with Protection Suzu that cleanses and makes allies invulnerable."
                },
                new Hero
                {
                    Id = 6,
                    Name = "Reinhardt",
                    Role = "Tank",
                    Difficulty = 2,
                    IsMyMain = false,
                    Description = "Armored knight with a huge barrier shield and a hammer."
                },
                new Hero
                {
                    Id = 7,
                    Name = "D.Va",
                    Role = "Tank",
                    Difficulty = 3,
                    IsMyMain = false,
                    Description = "Mech pilot who can eat projectiles with her Defense Matrix."
                },
                new Hero
                {
                    Id = 8,
                    Name = "Tracer",
                    Role = "Damage",
                    Difficulty = 4,
                    IsMyMain = false,
                    Description = "Fast flanker who blinks and rewinds time."
                },
                new Hero
                {
                    Id = 9,
                    Name = "Soldier: 76",
                    Role = "Damage",
                    Difficulty = 2,
                    IsMyMain = false,
                    Description = "Reliable rifle-wielding soldier with sprint and a healing field."
                },
                new Hero
                {
                    Id = 10,
                    Name = "Genji",
                    Role = "Damage",
                    Difficulty = 5,
                    IsMyMain = false,
                    Description = "Cyborg ninja who deflects projectiles and dashes through enemies."
                }
            );
        }
    }
}