using Database_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database_Layer.Interfaces
{
    public interface IDiscountService
    {
        (decimal, List<string>) CalculateDiscount(Booking booking, ApplicationUser? user);

        public decimal ApplySameTypeDiscount(Booking booking);

        public decimal ApplyDuckDiscount(Booking booking);

        public decimal ApplyWeekdayDiscount(Booking booking);

        public decimal ApplyNameLetterDiscount(Booking booking);

        public decimal ApplyCustomerCardDiscount(ApplicationUser? user);

    }
}
