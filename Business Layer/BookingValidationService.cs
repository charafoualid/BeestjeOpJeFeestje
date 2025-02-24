using Database_Layer.Enums;
using Database_Layer.Models;
using Database_Layer.Interfaces;

namespace Business_Layer
{
    public class BookingValidationService : IBookingValidationService
    {
        public List<string> ValidateBooking(Booking booking, ApplicationUser user)
        {
            var errors = new List<string>();

            errors.AddRange(ValidateDangerousAndFarmAnimals(booking));
            errors.AddRange(ValidatePenguinWeekend(booking));
            errors.AddRange(ValidateDesertAnimalsWinter(booking));
            errors.AddRange(ValidateSnowAnimalsSummer(booking));
            errors.AddRange(ValidateCustomerCardBookingLimit(booking, user));

            return errors;
        }

        // Beperkingen mbt klantenkaarten reguleren
        public List<string> ValidateCustomerCardBookingLimit(Booking booking, ApplicationUser user)
        {
            var errors = new List<string>();

            int maxAnimalsAllowed = user?.CustomerCard switch
            {
                CustomerCardType.Geen => 3,
                CustomerCardType.Zilver => 4,
                CustomerCardType.Goud => int.MaxValue, // Oneindig aantal
                CustomerCardType.Platinum => int.MaxValue, // Oneindig aantal + VIP toegestaan
                _ => 3 // Standaard geen kaart = 3 dieren max
            };

            int selectedAnimals = booking.BookingBeestjes.Count;

            if (selectedAnimals > maxAnimalsAllowed)
            {
                errors.Add($"Je mag maximaal {maxAnimalsAllowed} dieren boeken met jouw klantenkaart.");
            }

            if (user?.CustomerCard != CustomerCardType.Platinum)
            {
                bool hasVipAnimal = booking.BookingBeestjes.Any(bb => bb.Beestje != null && bb.Beestje.Type == BeestjeType.VIP);
                if (hasVipAnimal)
                {
                    errors.Add("Alleen klanten met een Platina klantenkaart mogen VIP-dieren boeken.");
                }
            }

            return errors;
        }

        // Je mag geen beestje boeken met het type ‘Leeuw’ of ‘IJsbeer’ als je ook een beestje boekt van het type ‘Boerderijdier
        public List<string> ValidateDangerousAndFarmAnimals(Booking booking)
        {
            var errors = new List<string>();

            // Debug: Print alle beestjes in de boeking
            Console.WriteLine("=== DEBUG: Inhoud van BookingBeestjes ===");
            foreach (var bb in booking.BookingBeestjes)
            {
                Console.WriteLine($"Beestje: Naam={bb.Beestje?.Naam ?? "NULL"}, Type={bb.Beestje?.Type.ToString() ?? "NULL"}");
            }
            Console.WriteLine("=== EINDE DEBUG ===");

            bool hasDangerousAnimal = booking.BookingBeestjes
                .Where(bb => bb.Beestje != null) // Check of Beestje niet null is
                .Any(bb => bb.Beestje.Naam == "Leeuw" || bb.Beestje.Naam == "IJsbeer");

            bool hasFarmAnimal = booking.BookingBeestjes
                .Where(bb => bb.Beestje != null) // Check of Beestje niet null is
                .Any(bb => bb.Beestje.Type == BeestjeType.Boerderij);

            if (hasDangerousAnimal && hasFarmAnimal)
            {
                errors.Add("Nom nom nom – Je kunt geen Leeuw of IJsbeer boeken samen met een Boerderijdier.");
            }

            return errors;
        }


        // Je mag geen beestje boeken met de naam ‘Pinguïn’ in het weekend
        public List<string> ValidatePenguinWeekend(Booking booking)
        {
            var errors = new List<string>();

            if (booking.BookingBeestjes
                .Where(bb => bb.Beestje != null) 
                .Any(bb => bb.Beestje.Naam == "Pinguïn") &&
                (booking.BookingDate.DayOfWeek == DayOfWeek.Saturday || booking.BookingDate.DayOfWeek == DayOfWeek.Sunday))
            {
                errors.Add("Dieren in pak werken alleen doordeweeks – Pinguïns zijn niet beschikbaar in het weekend.");
            }

            return errors;
        }

        // Je mag geen beestje boeken van het type ‘Woestijn’ in oktober t/m februari
        public List<string> ValidateDesertAnimalsWinter(Booking booking)
        {
            var errors = new List<string>();

            if (booking.BookingBeestjes
                .Where(bb => bb.Beestje != null) 
                .Any(bb => bb.Beestje.Type == BeestjeType.Woestijn) &&
                (booking.BookingDate.Month >= 10 || booking.BookingDate.Month <= 2))
            {
                errors.Add("Brrrr – Veel te koud voor Woestijn-dieren in de maanden oktober t/m februari.");
            }

            return errors;
        }

        // Je mag geen beestje boeken van het type ‘Sneeuw’ in juni t/m augustus
        public List<string> ValidateSnowAnimalsSummer(Booking booking)
        {
            var errors = new List<string>();

            if (booking.BookingBeestjes
                .Where(bb => bb.Beestje != null) 
                .Any(bb => bb.Beestje.Type == BeestjeType.Sneeuw) &&
                (booking.BookingDate.Month >= 6 && booking.BookingDate.Month <= 8))
            {
                errors.Add("Some People Are Worth Melting For – Sneeuw-dieren zijn niet beschikbaar in juni t/m augustus.");
            }

            return errors;
        }

    }
}
