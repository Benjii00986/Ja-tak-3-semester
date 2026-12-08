using JaTak.BusinessLogic.Services;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;
using Moq;

namespace JaTak.Tests.Services
{
    [TestFixture]
    public class OfferServiceTests
    {
        [Test]
        public void Test01_DeleteDraftOffer_OtherShopOwnersOffer_ThrowsKeyNotFoundException()
        {
            // Arrange
            var offerDao = new Mock<IOfferDao>();
            offerDao.Setup(x => x.GetOfferByIdAndShopOwnerIdAsync(1, 2)).ReturnsAsync((Offer?)null);
            var service = new OfferService(offerDao.Object);

            // Act
            AsyncTestDelegate act = async () => await service.DeleteDraftOfferAsync(1, 2);

            // Assert
            Assert.ThrowsAsync<KeyNotFoundException>(act);
        }

        [Test]
        public void Test02_DeleteDraftOffer_PublishedOffer_ThrowsInvalidOperationException()
        {
            // Arrange
            var offerDao = new Mock<IOfferDao>();
            offerDao.Setup(x => x.GetOfferByIdAndShopOwnerIdAsync(1, 1)).ReturnsAsync(new Offer { IsActive = true });
            var service = new OfferService(offerDao.Object);

            // Act
            AsyncTestDelegate act = async () => await service.DeleteDraftOfferAsync(1, 1);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(act);
        }

        [Test]
        public async Task Test03_DeleteDraftOffer_OwnDraft_ReturnsTrue()
        {
            // Arrange
            var offerDao = new Mock<IOfferDao>();
            offerDao.Setup(x => x.GetOfferByIdAndShopOwnerIdAsync(1, 1)).ReturnsAsync(new Offer { IsActive = false });
            offerDao.Setup(x => x.DeleteDraftOfferAsync(1, 1)).ReturnsAsync(true);
            var service = new OfferService(offerDao.Object);

            // Act
            bool actual = await service.DeleteDraftOfferAsync(1, 1);

            // Assert
            Assert.That(actual, Is.True);
        }
    }
}