using Business_Layer;
using Database_Layer.Enums;
using Database_Layer.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests
{
    [TestClass]
    public class DiscountServiceTests
    {
        private DiscountService _discountService;
        private Mock<ApplicationUser> _mockUser;
        private Mock<Booking> _mockBooking;


        [TestInitialize]
        public void Setup()
        {
            _discountService = new DiscountService();
            _mockUser = new Mock<ApplicationUser>();
            _mockBooking = new Mock<Booking>();
        }

        [TestMethod]
        public void ApplySameTypeDiscount_Success()
        {
            // Arrange
            _mockBooking.SetupGet(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Boerderij } }
            });

            // Act
            decimal discount = _discountService.ApplySameTypeDiscount(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0.10m, discount, "Bij 3 dieren van hetzelfde type wordt 10% korting toegepast.");
        }

        [TestMethod]
        public void ApplySameTypeDiscount_Fails()
        {
            // Arrange
            _mockBooking.SetupGet(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Sneeuw } }, 
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Boerderij } }
            });

            // Act
            decimal discount = _discountService.ApplySameTypeDiscount(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0m, discount, "Geen korting die toegepast wordt bij minder dan 3 dieren.");
        }

        //[TestMethod]
        //public void ApplyDuckDiscount()
        //{
        //    // Het is een random 1 op 6, dus de enige optie is om de random te forceren 1 terug te geven?
        //    // Leek me geen logische unittest
        //}

        [TestMethod]
        public void ApplyWeekdayDiscount_Success()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 2, 24)); 

            // Act
            decimal discount = _discountService.ApplyWeekdayDiscount(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0.15m, discount, "Op maandag 15% korting.");
        }

        [TestMethod]
        public void ApplyWeekdayDiscount_Fails()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 2, 26)); 

            // Act
            decimal discount = _discountService.ApplyWeekdayDiscount(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0m, discount, "Buiten maandag en dinsdag geen 15% korting.");
        }

        [TestMethod]
        public void ApplyCustomerCardDiscount_Success()
        {
            // Arrange
            _mockUser.Setup(u => u.CustomerCard).Returns(CustomerCardType.Zilver);

            // Act
            decimal discount = _discountService.ApplyCustomerCardDiscount(_mockUser.Object);

            // Assert
            Assert.AreEqual(0.10m, discount, "Klanten met een klantenkaart krijgen standaard 10% korting");
        }

        [TestMethod]
        public void ApplyCustomerCardDiscount_Fails()
        {
            // Arrange
            _mockUser.Setup(u => u.CustomerCard).Returns(CustomerCardType.Geen);

            // Act
            decimal discount = _discountService.ApplyCustomerCardDiscount(_mockUser.Object);

            // Assert
            Assert.AreEqual(0m, discount, "Klanten met een klantenkaart krijgen standaard 10% korting");
        }
    }
}
