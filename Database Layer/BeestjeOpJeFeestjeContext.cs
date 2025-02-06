using Database_Layer.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Database_Layer
{
    public class BeestjeOpJeFeestjeContext : DbContext
    {
        public BeestjeOpJeFeestjeContext()
        {
            
        }

        public BeestjeOpJeFeestjeContext(DbContextOptions<BeestjeOpJeFeestjeContext> options) : base(options)
        {

        }

        public DbSet<Beestje> Beestjes { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data
            modelBuilder.Entity<Beestje>().HasData(
                // Jungle
                new Beestje { Id = 1, Naam = "Aap", Type = BeestjeType.Jungle, Prijs = 120.00m, Afbeelding = "/img/aap.jpg" },
                new Beestje { Id = 2, Naam = "Olifant", Type = BeestjeType.Jungle, Prijs = 600.00m, Afbeelding = "/img/olifant.jpg" },
                new Beestje { Id = 3, Naam = "Zebra", Type = BeestjeType.Jungle, Prijs = 300.00m, Afbeelding = "/img/zebra.jpg" },
                new Beestje { Id = 4, Naam = "Leeuw", Type = BeestjeType.Jungle, Prijs = 500.00m, Afbeelding = "/img/leeuw.jpg" },

                // Boerderij
                new Beestje { Id = 5, Naam = "Hond", Type = BeestjeType.Boerderij, Prijs = 100.00m, Afbeelding = "/img/hond.jpg" },
                new Beestje { Id = 6, Naam = "Ezel", Type = BeestjeType.Boerderij, Prijs = 250.00m, Afbeelding = "/img/ezel.jpg" },
                new Beestje { Id = 7, Naam = "Koe", Type = BeestjeType.Boerderij, Prijs = 150.00m, Afbeelding = "/img/koe.jpg" },
                new Beestje { Id = 8, Naam = "Eend", Type = BeestjeType.Boerderij, Prijs = 50.00m, Afbeelding = "/img/eend.jpg" },
                new Beestje { Id = 9, Naam = "Kuiken", Type = BeestjeType.Boerderij, Prijs = 30.00m, Afbeelding = "/img/kuiken.jpg" },

                // Sneeuw
                new Beestje { Id = 10, Naam = "Pinguïn", Type = BeestjeType.Sneeuw, Prijs = 200.00m, Afbeelding = "/img/pinguin.jpg" },
                new Beestje { Id = 11, Naam = "IJsbeer", Type = BeestjeType.Sneeuw, Prijs = 400.00m, Afbeelding = "/img/ijsbeer.jpg" },
                new Beestje { Id = 12, Naam = "Zeehond", Type = BeestjeType.Sneeuw, Prijs = 250.00m, Afbeelding = "/img/zeehond.jpg" },

                // Woestijn
                new Beestje { Id = 13, Naam = "Kameel", Type = BeestjeType.Woestijn, Prijs = 350.00m, Afbeelding = "/img/kameel.jpg" },
                new Beestje { Id = 14, Naam = "Slang", Type = BeestjeType.Woestijn, Prijs = 80.00m, Afbeelding = "/img/slang.jpg" },

                // VIP
                new Beestje { Id = 15, Naam = "T-Rex", Type = BeestjeType.VIP, Prijs = 1000.00m, Afbeelding = "/img/trex.jpg" },
                new Beestje { Id = 16, Naam = "Unicorn", Type = BeestjeType.VIP, Prijs = 5000.00m, Afbeelding = "/img/unicorn.jpg" }
            );
        }
    }
}
