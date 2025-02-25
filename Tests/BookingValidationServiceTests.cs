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

            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje> 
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
            Assert.AreEqual(0, errors.Count, "Goude klantenkaarten hebben geen boeklimiet, geen foutmelding");
        }

        [TestMethod]
        public void ValidateCustomerCardBookingLimit_SilverCard_Fails()
        {
            // Arrange
            _mockUser.SetupGet(u => u.CustomerCard).Returns(CustomerCardType.Zilver); // SetupGet wegens de overerving van IdentityUser die geen overriding toelaat, desondanks gebruik van virtual

            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje> 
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
            Assert.AreEqual(1, errors.Count, "Zilvere klantenkarten hebben een max van 4 dieren, foutmelding");
        }

        [TestMethod]
        public void ValidateDangerousAndFarmAnimals_Success()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Zebra", Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Naam = "Zeehond", Type = BeestjeType.Sneeuw } },
                new BookingBeestje { Beestje = new Beestje { Naam = "Kuiken", Type = BeestjeType.Boerderij } } 
            });

            // Act
            var errors = _bookingValidationService.ValidateDangerousAndFarmAnimals(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0, errors.Count, "Geen leeuw of ijsbeer samen met een boerderijdier, geen foutmelding");
        }

        [TestMethod]
        public void ValidateDangerousAndFarmAnimals_Fails()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Leeuw", Type = BeestjeType.Jungle } },
                new BookingBeestje { Beestje = new Beestje { Naam = "Zeehond", Type = BeestjeType.Sneeuw } },
                new BookingBeestje { Beestje = new Beestje { Naam = "Kuiken", Type = BeestjeType.Boerderij } }
            });

            // Act
            var errors = _bookingValidationService.ValidateDangerousAndFarmAnimals(_mockBooking.Object);

            // Assert
            Assert.AreEqual(1, errors.Count, "Leeuw of ijsbeer mag niet met een boerderijdier, foutmelding");
        }

        [TestMethod]
        public void ValidatePenguinWeekend_Success()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 3, 3));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Pinguïn", Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidatePenguinWeekend(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0, errors.Count, "Pinguins mag doordeweeks geboekt worden, geen foutmelding");
        }

        [TestMethod]
        public void ValidatePenguinWeekend_Fails()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 3, 1));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Pinguïn", Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidatePenguinWeekend(_mockBooking.Object);

            // Assert
            Assert.AreEqual(1, errors.Count, "Pinguins mogen niet in het weekend geboekt worden, foutmelding");
        }

        [TestMethod]
        public void ValidateDesertAnimalsWinter_Success()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 3, 1));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Kameel", Type = BeestjeType.Woestijn } }
            });

            // Act
            var errors = _bookingValidationService.ValidateDesertAnimalsWinter(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0, errors.Count, "Kameel mag buiten het winterseizoen geboekt worden, geen foutmelding");

        }

        [TestMethod]
        public void ValidateDesertAnimalsWinter_Fails()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 2, 1));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Kameel", Type = BeestjeType.Woestijn } }
            });

            // Act
            var errors = _bookingValidationService.ValidateDesertAnimalsWinter(_mockBooking.Object);

            // Assert
            Assert.AreEqual(1, errors.Count, "Kameel mag niet in het winterseizoen geboekt worden, foutmelding");

        }

        [TestMethod]
        public void ValidateSnowAnimalsSummer_Success()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 5, 1));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Ijsbeer", Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidateSnowAnimalsSummer(_mockBooking.Object);

            // Assert
            Assert.AreEqual(0, errors.Count, "Dier van het type sneeuw mag buiten het zomerseizoen geboekt worden, geen foutmelding");

        }

        [TestMethod]
        public void ValidateSnowAnimalsSummer_Fails()
        {
            // Arrange
            _mockBooking.Setup(b => b.BookingDate).Returns(new DateTime(2025, 6, 1));
            _mockBooking.Setup(b => b.BookingBeestjes).Returns(new List<BookingBeestje>
            {
                new BookingBeestje { Beestje = new Beestje { Naam = "Ijsbeer", Type = BeestjeType.Sneeuw } }
            });

            // Act
            var errors = _bookingValidationService.ValidateSnowAnimalsSummer(_mockBooking.Object);

            // Assert
            Assert.AreEqual(1, errors.Count, "Dier van het type sneeuw mag niet in het zomerseizoen geboekt worden, foutmelding");

        }
    }
}
