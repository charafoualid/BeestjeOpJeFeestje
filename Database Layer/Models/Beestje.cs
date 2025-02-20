using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Database_Layer.Enums;

namespace Database_Layer.Models
{
    public class Beestje
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Naam { get; set; }

        [Required]
        [MaxLength(50)]
        public BeestjeType Type { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Prijs { get; set; }

        [MaxLength(255)]
        public string? Afbeelding { get; set; }

        //public ICollection<BookingBeestje> BookingBeestjes { get; set; }
    }
}
