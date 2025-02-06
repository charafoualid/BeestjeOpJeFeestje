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
                new Beestje { Id = 1, Naam = "Koe", Type = "Boerderij", Prijs = 150.00m, Afbeelding = "/img/koe.jpg" },
                new Beestje { Id = 2, Naam = "Leeuw", Type = "Jungle", Prijs = 500.00m, Afbeelding = "/img/leeuw.jpg" },
                new Beestje { Id = 3, Naam = "Pinguïn", Type = "Sneeuw", Prijs = 200.00m, Afbeelding = "/img/pinguin.jpg" }
            );
        }
    }
}
