using JaTak.App.Models;

namespace JaTak.Tests
{
    [TestFixture]
    public class OfferViewModelTests
    {

        [Test]
        public void Test01_StockColorClass_5Remaining_ReturnsRed()
        {
            // Arrange
            var offer = new OfferViewModel
            {
                Quantity = 100,
                QuantityLeft = 5
            };

            // Act
            var actual = offer.StockColorClass;

            // Assert
            Assert.That(actual, Is.EqualTo("stock-red"));
        }

        [Test]
        public void Test02_StockText_LowStock_ReturnsLowStockText()
        {
            // Arrange
            var offer = new OfferViewModel
            {
                Quantity = 100,
                QuantityLeft = 5
            };

            // Act
            var actual = offer.StockText;

            // Assert
            Assert.That(actual, Is.EqualTo("KUN FÅ TILBAGE!"));
        }

        [Test]
        public void Test03_StockColorClass_NoStockRemaining_ReturnsRed()
        {
            // Arrange
            var offer = new OfferViewModel
            {
                Quantity = 100,
                QuantityLeft = 0
            };

            // Act
            var actual = offer.StockColorClass;

            // Assert
            Assert.That(actual, Is.EqualTo("stock-red"));
        }

        [Test]
        public void Test04_StockText_NoStockRemaining_ReturnsSoldOutMessage()
        {
            // Arrange
            var offer = new OfferViewModel
            {
                Quantity = 100,
                QuantityLeft = 0
            };

            // Act
            var actual = offer.StockText;

            // Assert
            Assert.That(actual, Is.EqualTo("UDSOLGT"));
        }

        [Test]
        public void Test05_StockText_NormalStockLevel_ReturnsEmpty()
        {
            // Arrange
            var offer = new OfferViewModel
            {
                Quantity = 100,
                QuantityLeft = 6
            };

            // Act
            var actual = offer.StockText;

            // Assert
            Assert.That(actual, Is.Empty);
        }
    }
}