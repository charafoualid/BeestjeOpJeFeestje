using Database_Layer.Models;
using Database_Layer.Seeding;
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
            BeestjeSeedData.Seed(modelBuilder);
        }
    }
}
