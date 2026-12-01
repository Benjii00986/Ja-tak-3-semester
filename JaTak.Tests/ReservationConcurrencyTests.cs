using JaTak.DataAccess.Connections;
using JaTak.DataAccess.Models;
using JaTak.DataAccess.Repositories;
using Microsoft.Data.SqlClient;

namespace JaTak.Tests
{
    [TestFixture]
    public class ReservationConcurrencyTests
    {
        private static readonly string ConnectionString =
    Environment.GetEnvironmentVariable("JATAK_TEST_DB")
    ?? @"Server=(localdb)\MSSQLLocalDB;Database=JaTakLocal;Trusted_Connection=True;TrustServerCertificate=True";

        private int _offerId;

        [SetUp]
        public async Task SetUp()
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();

            string query = """
                INSERT INTO JaTakOffers
                (ProductName, ShopName, Price, PickupPoint, OriginalPrice, Quantity, QuantityLeft)
                OUTPUT INSERTED.OfferId
                VALUES ('Testvare', 'Testbutik', 10, 'Kassen', 20, 1, 1)
                """;

            using SqlCommand command = new SqlCommand(query, connection);
            _offerId = Convert.ToInt32(await command.ExecuteScalarAsync());
        }

        [TearDown]
        public async Task TearDown()
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();

            string query = """
                DELETE FROM JaTakReservations WHERE OfferId = @OfferId;
                DELETE FROM JaTakOffers WHERE OfferId = @OfferId;
                """;

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@OfferId", _offerId);
            await command.ExecuteNonQueryAsync();
        }

        [Test]
        public async Task Test01_TwoUsersReserveLastItem_OnlyOneSucceeds()
        {
            // Arrange
            var connectionFactory = new SqlConnectionFactory(ConnectionString);
            var reservationRepository = new ReservationRepository(connectionFactory);
            var offerRepository = new OfferRepository(connectionFactory);

            var reservation1 = new Reservation { UserId = 1, OfferId = _offerId, Quantity = 1, PickupCode = "TEST01" };
            var reservation2 = new Reservation { UserId = 2, OfferId = _offerId, Quantity = 1, PickupCode = "TEST02" };

            // Act
            int?[] results = await Task.WhenAll(
                Task.Run(() => reservationRepository.CreateReservationAsync(reservation1)),
                Task.Run(() => reservationRepository.CreateReservationAsync(reservation2)));

            Offer? offer = await offerRepository.GetOfferByIdAsync(_offerId);

            // Assert
            Assert.That(results.Count(result => result != null), Is.EqualTo(1));
            Assert.That(offer, Is.Not.Null);
            Assert.That(offer.QuantityLeft, Is.EqualTo(0));
        }
    }
}