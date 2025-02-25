using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Layer.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerId { get; set; }  // Verwijzing naar de gebruiker die boekt
        [ForeignKey("CustomerId")]
        public ApplicationUser Customer { get; set; }

        [Required]
        public virtual DateTime BookingDate { get; set; }  // De dag van het feestje

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }  // Berekende prijs (incl. korting)

        public virtual ICollection<BookingBeestje> BookingBeestjes { get; set; }  // Veel-op-veel relatie
    }
}
