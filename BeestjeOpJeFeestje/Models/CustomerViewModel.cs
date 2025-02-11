using Database_Layer.Enums;
using System.ComponentModel.DataAnnotations;

namespace BeestjeOpJeFeestje.Models
{
    public class CustomerViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "Naam is verplicht.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "E-mail is verplicht.")]
        [EmailAddress(ErrorMessage = "Gebruik een geldige emailadres.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Nummer is verplicht.")]
        [RegularExpression(@"^((\+31|0)6[- ]?\d{8})$", ErrorMessage = "Gebruik een geldig Nederlands 06-nummer.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Adres is verplicht.")]
        public string Address { get; set; }

        public CustomerCardType CustomerCard { get; set; }
    }
}
