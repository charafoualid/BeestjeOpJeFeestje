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

        public DbSet<Beestje> Beestjes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            BeestjeSeedData.Seed(modelBuilder);
        }
    }
}
