using Database_Layer.Enums;
using Database_Layer.Models;
using Database_Layer.Interfaces;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Layer
{
    public class DiscountService : IDiscountService
    {
        private const decimal MAX_DISCOUNT = 0.60m;

        public (decimal, List<string>) CalculateDiscount(Booking booking, ApplicationUser? user)
        {
            decimal totalDiscount = 0m;
            List<string> discountDescriptions = new List<string>();

            // 10% korting bij min 3 dieren van hetzelfde type
            decimal sameTypeDiscount = ApplySameTypeDiscount(booking);
            if (sameTypeDiscount > 0) discountDescriptions.Add("10% korting voor 3 of meer dieren van hetzelfde type.");
            totalDiscount += sameTypeDiscount;

            // 1 op 6 kans op 50% korting bij een 'Eend'
            decimal duckDiscount = ApplyDuckDiscount(booking);
            if (duckDiscount > 0) discountDescriptions.Add("Geluk! 50% korting omdat je een 'Eend' hebt geboekt.");
            totalDiscount += duckDiscount;

            // 15% korting op maandag of dinsdag
            decimal weekdayDiscount = ApplyWeekdayDiscount(booking);
            if (weekdayDiscount > 0) discountDescriptions.Add("15% korting voor een boeking op maandag of dinsdag.");
            totalDiscount += weekdayDiscount;

            // 2% extra korting per unieke letter in beestje-naam
            decimal nameLetterDiscount = ApplyNameLetterDiscount(booking);
            if (nameLetterDiscount > 0) discountDescriptions.Add($"{nameLetterDiscount * 100}% korting door unieke letters in de beestje-namen.");
            totalDiscount += nameLetterDiscount;

            // 10% korting voor klanten met een klantenkaart
            decimal customerCardDiscount = ApplyCustomerCardDiscount(user);
            if (customerCardDiscount > 0) discountDescriptions.Add("10% korting voor klanten met een klantenkaart.");
            totalDiscount += customerCardDiscount;

            // Maximaal 60% korting toepassen
            totalDiscount = Math.Min(totalDiscount, MAX_DISCOUNT);
            if (totalDiscount == MAX_DISCOUNT) discountDescriptions.Add("Maximale korting van 60% bereikt.");

            return (totalDiscount, discountDescriptions);
        }

        // 10% korting bij min 3 dieren van hetzelfde type
        public decimal ApplySameTypeDiscount(Booking booking)
        {
            bool hasThreeOfSameType = booking.BookingBeestjes
                .Where(bb => bb.Beestje != null)
                .GroupBy(bb => bb.Beestje.Type)
                .Any(group => group.Count() >= 3);

            if (hasThreeOfSameType)
            {
                return 0.10m;
            }

            return 0m;
        }

        // 1 op 6 kans op 50% korting bij een 'Eend'
        public decimal ApplyDuckDiscount(Booking booking)
        {
            bool hasDuck = booking.BookingBeestjes.Any(bb => bb.Beestje != null && bb.Beestje.Naam == "Eend");
            if (hasDuck && new Random().Next(1, 7) == 1)
            {
                return 0.50m;
            }

            return 0m;
        }

        // 15% korting op maandag of dinsdag
        public decimal ApplyWeekdayDiscount(Booking booking)
        {
            if (booking.BookingDate.DayOfWeek == DayOfWeek.Monday || booking.BookingDate.DayOfWeek == DayOfWeek.Tuesday)
            {
                return 0.15m; 
            }
            return 0m;
        }

        // 2% extra korting per unieke letter in een beestje-naam (A = 2%, B = 2%, C = 2%, etc.)
        public decimal ApplyNameLetterDiscount(Booking booking)
        {
            var allNames = string.Concat(booking.BookingBeestjes
                .Where(bb => bb.Beestje != null)
                .Select(bb => bb.Beestje.Naam.ToUpper()));

            int letterBonus = new HashSet<char>(allNames).Count * 2;
            return letterBonus / 100m; // Omzetten naar decimaal (bijv. 6% = 0.06m)
        }

        // 10% korting voor klanten met een klantenkaart
        public decimal ApplyCustomerCardDiscount(ApplicationUser? user)
        {
            if (user != null && user.CustomerCard != CustomerCardType.Geen)
            {
                return 0.10m; 
            }
            return 0m;
        }
    }
}
