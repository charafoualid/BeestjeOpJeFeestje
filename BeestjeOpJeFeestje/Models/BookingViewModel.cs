using Database_Layer.Models;
using System.ComponentModel.DataAnnotations;

namespace BeestjeOpJeFeestje.Models
{
    public class BookingViewModel
    {
        public int Id { get; set; }

        public int Step { get; set; } = 1;

        [Required]
        public DateTime Date { get; set; }

        public List<BeestjesViewModel> BeschikbareBeestjes { get; set; } = new List<BeestjesViewModel>();

        public List<int> SelectedBeestjes { get; set; } = new();

        // Gegevens van de boeker
        [Required(ErrorMessage = "Naam is verplicht.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "E-mail is verplicht.")]
        [EmailAddress(ErrorMessage = "Gebruik een geldige emailadres.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Nummer is verplicht.")]
        [RegularExpression(@"^((\+31|0)6[- ]?\d{8})$", ErrorMessage = "Gebruik een geldig Nederlands 06-nummer.")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Adres is verplicht.")]
        public string? Address { get; set; }

        // 
        public decimal TotalPrice { get; set; }
        public List<BeestjesViewModel> SelectedBeestjesDetails { get; set; }

        public bool IsUserLoggedIn { get; set; }

        public decimal DiscountPercentage { get; set; }

        public List<string> DiscountDescriptions { get; set; } = new List<string>();
    }

}
