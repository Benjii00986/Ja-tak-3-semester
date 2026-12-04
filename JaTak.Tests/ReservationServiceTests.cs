using JaTak.BusinessLogic.Services;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;
using Moq;

namespace JaTak.Tests.Services
{
    [TestFixture]
    public class ReservationServiceTests
    {
        private const string KeycloakId = "test-id";

        [Test]
        public async Task Test01_CreateReservation_ValidRequest_ReturnsReservation()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var offerDao = new Mock<IOfferDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 1 });

            offerDao
                .Setup(x => x.GetOfferByIdAsync(1))
                .ReturnsAsync(new Offer { IsActive = true, QuantityLeft = 1 });

            reservationDao
                .Setup(x => x.CreateReservationAsync(It.IsAny<Reservation>()))
                .ReturnsAsync((int?)1);

            var service = new ReservationService(
                reservationDao.Object,
                offerDao.Object,
                userDao.Object);

            // Act
            var actual = await service.CreateReservationAsync(KeycloakId, 1, 1);

            // Assert
            Assert.That(actual.ReservationId, Is.EqualTo(1));
            Assert.That(actual.UserId, Is.EqualTo(1));
            Assert.That(actual.OfferId, Is.EqualTo(1));
            Assert.That(actual.Quantity, Is.EqualTo(1));
        }

        [Test]
        public void Test02_CreateReservation_EmptyKeycloakId_ThrowsArgumentException()
        {
            // Arrange
            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                Mock.Of<IOfferDao>(),
                Mock.Of<IJaTakUserDao>());

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync("", 1, 1);

            // Assert
            Assert.ThrowsAsync<ArgumentException>(act);
        }

        [Test]
        public void Test03_CreateReservation_ZeroQuantity_ThrowsArgumentException()
        {
            // Arrange
            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                Mock.Of<IOfferDao>(),
                Mock.Of<IJaTakUserDao>());

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 0);

            // Assert
            Assert.ThrowsAsync<ArgumentException>(act);
        }

        [Test]
        public void Test04_CreateReservation_NegativeQuantity_ThrowsArgumentException()
        {
            // Arrange
            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                Mock.Of<IOfferDao>(),
                Mock.Of<IJaTakUserDao>());

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, -1);

            // Assert
            Assert.ThrowsAsync<ArgumentException>(act);
        }

        [Test]
        public void Test05_CreateReservation_UserNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync((JaTakUser?)null);

            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 1);

            // Assert
            Assert.ThrowsAsync<KeyNotFoundException>(act);
        }

        [Test]
        public void Test06_CreateReservation_OfferNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var offerDao = new Mock<IOfferDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 1 });

            offerDao
                .Setup(x => x.GetOfferByIdAsync(1))
                .ReturnsAsync((Offer?)null);

            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                offerDao.Object,
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 1);

            // Assert
            Assert.ThrowsAsync<KeyNotFoundException>(act);
        }

        [Test]
        public void Test07_CreateReservation_InactiveOffer_ThrowsInvalidOperationException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var offerDao = new Mock<IOfferDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 1 });

            offerDao
                .Setup(x => x.GetOfferByIdAsync(1))
                .ReturnsAsync(new Offer { IsActive = false });

            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                offerDao.Object,
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 1);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(act);
        }

        [Test]
        public void Test08_CreateReservation_InsufficientQuantity_ThrowsInvalidOperationException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var offerDao = new Mock<IOfferDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 1 });

            offerDao
                .Setup(x => x.GetOfferByIdAsync(1))
                .ReturnsAsync(new Offer
                {
                    IsActive = true,
                    QuantityLeft = 1
                });

            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                offerDao.Object,
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 2);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(act);
        }

        [Test]
        public void Test09_CreateReservation_DaoReturnsNull_ThrowsInvalidOperationException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var offerDao = new Mock<IOfferDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 1 });

            offerDao
                .Setup(x => x.GetOfferByIdAsync(1))
                .ReturnsAsync(new Offer
                {
                    IsActive = true,
                    QuantityLeft = 1
                });

            reservationDao
                .Setup(x => x.CreateReservationAsync(It.IsAny<Reservation>()))
                .ReturnsAsync((int?)null);

            var service = new ReservationService(
                reservationDao.Object,
                offerDao.Object,
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.CreateReservationAsync(KeycloakId, 1, 1);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(act);
        }

        [Test]
        public async Task Test10_GetReservationsByUser_OnlyFetchesOwnReservations()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 5 });

            var service = new ReservationService(
                reservationDao.Object,
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            await service.GetReservationsByUserAsync(KeycloakId);

            // Assert
            reservationDao.Verify(x => x.GetReservationsByUserIdAsync(5), Times.Once);
            reservationDao.VerifyNoOtherCalls();
        }

        [Test]
        public async Task Test11_GetReservationsByUser_NoReservations_ReturnsEmptyList()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 5 });

            reservationDao
                .Setup(x => x.GetReservationsByUserIdAsync(5))
                .ReturnsAsync(new List<ReservationOverview>());

            var service = new ReservationService(
                reservationDao.Object,
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            var actual = await service.GetReservationsByUserAsync(KeycloakId);

            // Assert
            Assert.That(actual, Is.Empty);
        }

        [Test]
        public void Test12_GetReservationsByUser_UserNotFound_ThrowsKeyNotFoundException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync((JaTakUser?)null);

            var service = new ReservationService(
                Mock.Of<IReservationDao>(),
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.GetReservationsByUserAsync(KeycloakId);

            // Assert
            Assert.ThrowsAsync<KeyNotFoundException>(act);
        }
        [Test]
        public async Task Test13_GetReservationDetails_OwnReservation_ReturnsDetails()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 5 });

            reservationDao
                .Setup(x => x.GetReservationDetailsAsync(1, 5))
                .ReturnsAsync(new ReservationDetails { ReservationId = 1 });

            var service = new ReservationService(
                reservationDao.Object,
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            var actual = await service.GetReservationDetailsAsync(KeycloakId, 1);

            // Assert
            Assert.That(actual.ReservationId, Is.EqualTo(1));
        }

        [Test]
        public void Test14_GetReservationDetails_NotFoundOrOtherUser_ThrowsKeyNotFoundException()
        {
            // Arrange
            var userDao = new Mock<IJaTakUserDao>();
            var reservationDao = new Mock<IReservationDao>();

            userDao
                .Setup(x => x.GetByKeycloakIdAsync(KeycloakId))
                .ReturnsAsync(new JaTakUser { UserId = 5 });

            reservationDao
                .Setup(x => x.GetReservationDetailsAsync(99, 5))
                .ReturnsAsync((ReservationDetails?)null);

            var service = new ReservationService(
                reservationDao.Object,
                Mock.Of<IOfferDao>(),
                userDao.Object);

            // Act
            AsyncTestDelegate act = async () =>
                await service.GetReservationDetailsAsync(KeycloakId, 99);

            // Assert
            Assert.ThrowsAsync<KeyNotFoundException>(act);
        }

    }
}