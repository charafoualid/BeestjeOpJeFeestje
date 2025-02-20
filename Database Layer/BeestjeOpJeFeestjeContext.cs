using Database_Layer.Models;
using Database_Layer.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Database_Layer
{
    public class BeestjeOpJeFeestjeContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public BeestjeOpJeFeestjeContext()
        {
            
        }

        public BeestjeOpJeFeestjeContext(DbContextOptions<BeestjeOpJeFeestjeContext> options) : base(options)
        {

        }

        // Tabellen
        public DbSet<Beestje> Beestjes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingBeestje> BookingBeestjes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            BeestjeSeedData.Seed(modelBuilder);

            // Relatie tussen BookingBeestje en Booking
            modelBuilder.Entity<BookingBeestje>()
                .HasOne(bb => bb.Booking)
                .WithMany(b => b.BookingBeestjes)
                .HasForeignKey(bb => bb.BookingId)
                .OnDelete(DeleteBehavior.Cascade);  // Zorg ervoor dat de boeking ook verwijderd wordt bij verwijderen van BookingBeestje

            // Relatie tussen BookingBeestje en Beestje
            modelBuilder.Entity<BookingBeestje>()
                .HasOne(bb => bb.Beestje)
                .WithMany() // Beestje heeft geen inverse navigatie naar BookingBeestje
                .HasForeignKey(bb => bb.BeestjeId)  // Gebruik BeestjeId expliciet
                .OnDelete(DeleteBehavior.Cascade);  // Zorg ervoor dat Beestje niet verwijderd wordt door cascade, tenzij dat gewenst is
        }

    }
}
