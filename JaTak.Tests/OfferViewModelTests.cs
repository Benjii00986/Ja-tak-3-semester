using JaTak.App.Models;

namespace JaTak.Tests.Models
{
    [TestFixture]
    public class OfferViewModelTests
    {
        [TestCase(20, 10, "stock-green")]
        [TestCase(20, 9, "stock-orange")]
        [TestCase(20, 5, "stock-orange")]
        [TestCase(20, 4, "stock-red")]
        [TestCase(20, 0, "stock-red")]
        public void Test01_StockColorClass_ReturnsCorrectColor(int quantity, int quantityLeft, string expected)
        {
            // Arrange
            var offer = new OfferViewModel { Quantity = quantity, QuantityLeft = quantityLeft };

            // Act
            string actual = offer.StockColorClass;

            // Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void Test02_StockText_SoldOut_ReturnsUdsolgt()
        {
            // Arrange
            var offer = new OfferViewModel { Quantity = 20, QuantityLeft = 0 };

            // Act
            string actual = offer.StockText;

            // Assert
            Assert.That(actual, Is.EqualTo("UDSOLGT"));
        }
    }
}