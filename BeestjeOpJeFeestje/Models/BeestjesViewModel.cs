using Database_Layer.Models;
using System.ComponentModel.DataAnnotations;

namespace BeestjeOpJeFeestje.Models
{
    public class BeestjesViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naam is verplicht.")]
        [StringLength(50, ErrorMessage = "Naam mag maximaal 50 tekens bevatten.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Naam mag alleen letters en spaties bevatten.")]
        public string Naam { get; set; }

        [Required(ErrorMessage = "Je moet een type selecteren.")]
        public BeestjeType Type { get; set; }

        [Required(ErrorMessage = "Prijs is verplicht.")]
        [Range(0.01, 1000, ErrorMessage = "Prijs moet tussen €0,01 en €1000 liggen.")]
        public decimal Prijs { get; set; }

        public string? Afbeelding { get; set; }
    }
}
