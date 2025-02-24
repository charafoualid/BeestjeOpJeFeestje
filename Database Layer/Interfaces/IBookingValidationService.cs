using Database_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Layer.Interfaces
{
    public interface IBookingValidationService
    {
        List<string> ValidateBooking(Booking booking, ApplicationUser user);
        List<string> ValidateCustomerCardBookingLimit(Booking booking, ApplicationUser user);
        List<string> ValidateDangerousAndFarmAnimals(Booking booking);
        List<string> ValidatePenguinWeekend(Booking booking);
        List<string> ValidateDesertAnimalsWinter(Booking booking);
        List<string> ValidateSnowAnimalsSummer(Booking booking);
    }
}
