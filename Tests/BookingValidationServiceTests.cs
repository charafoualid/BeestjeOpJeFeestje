using Business_Layer;
using Database_Layer.Enums;
using Database_Layer.Models;
using Moq;
namespace Tests
{
    [TestClass]
    public class BookingValidationServiceTests
    {
        private BookingValidationService _bookingValidationService;
        private Mock<ApplicationUser> _mockUser;
        private Mock<Booking> _mockBooking;


        [TestInitialize]
        public void Setup()
        {
            _bookingValidationService = new BookingValidationService();
            _mockUser = new Mock<ApplicationUser>();
            _mockBooking = new Mock<Booking>();
        }

        [TestMethod]
        public void ValidateCustomerCardBookingLimit_GoldCard_Success()
        {
            // Arrange
            _mockUser.SetupGet(u => u.CustomerCard).Returns(CustomerCardType.Goud); // SetupGet wegens de overerving van IdentityUser die geen overriding toelaat, desondanks gebruik van virtual

            _mockBooking.SetupGet(b => b.BookingBeestjes).Returns(new List<BookingBeestje> // SetupGet wegens de overerving van IdentityUser die geen overriding toelaat, desondanks gebruik van virtual
            {
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Boerderij } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Sneeuw } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Woestijn } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidateCustomerCardBookingLimit(_mockBooking.Object, _mockUser.Object);

            // Assert
            Assert.AreEqual(0, errors.Count, "Gold card users have no amount limitations");
        }

        [TestMethod]
        public void ValidateCustomerCardBookingLimit_SilverCard_Fails()
        {
            // Arrange
            _mockUser.SetupGet(u => u.CustomerCard).Returns(CustomerCardType.Zilver); // SetupGet wegens de overerving van IdentityUser die geen overriding toelaat, desondanks gebruik van virtual

            _mockBooking.SetupGet(b => b.BookingBeestjes).Returns(new List<BookingBeestje> // SetupGet wegens de overerving van IdentityUser die geen overriding toelaat, desondanks gebruik van virtual
            {
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Boerderij } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Sneeuw } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Woestijn } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidateCustomerCardBookingLimit(_mockBooking.Object, _mockUser.Object);

            // Assert
            Assert.AreEqual(1, errors.Count, "Silver card users have a max of 4 animals");
        }
    }
}
