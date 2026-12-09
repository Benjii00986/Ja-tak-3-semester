using JaTak.DataAccess.Connections;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;
using Microsoft.Data.SqlClient;


// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 20-11-2026

namespace JaTak.DataAccess.Dao
{
    /// <summary>
    /// Handles database operations related to offers.
    /// Retrieves offer data from the JaTakOffers table.
    /// </summary>
    public class OfferDao : IOfferDao
    {
        private readonly SqlConnectionFactory _connectionFactory;

        /// <summary>
        /// Initializes a new instance of the OfferDao class.
        /// </summary>
        /// <param name="connectionFactory">
        /// Factory used to create SQL database connections.
        /// </param>
        public OfferDao(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Retrieves all active offers from the database.
        /// The offers are ordered by their unique ID.
        /// </summary>
        /// <returns>
        /// A list containing all active offers.
        /// Returns an empty list if no active offers are found.
        /// </returns>
        public async Task<List<Offer>> GetActiveOffersAsync(int? categoryId = null)
        {
            List<Offer> offers = new List<Offer>();

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = @"
    SELECT
        o.OfferId,
        o.ProductName,
        o.Description,
        o.ImageUrl,
        o.ShopName,
        o.Price,
        o.IsActive,
        o.PickupPoint,
        o.PickupStartDateTime,
        o.PickupEndDateTime,
        o.OriginalPrice,
        o.Quantity,
        o.QuantityLeft,
        o.CategoryId,
        c.Name AS CategoryName,
        o.CreatedAt,
        ISNULL(r.UnitsReservedToday, 0) AS UnitsReservedToday
    FROM JaTakOffers o
    LEFT JOIN JaTakCategories c
        ON c.CategoryId = o.CategoryId
    LEFT JOIN (
        SELECT OfferId, SUM(Quantity) AS UnitsReservedToday
        FROM JaTakReservations
        WHERE ReservedAt >= CAST(GETDATE() AS DATE)
          AND ReservedAt < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
        GROUP BY OfferId
    ) r ON r.OfferId = o.OfferId
    WHERE o.IsActive = 1
        AND (@CategoryId IS NULL OR o.CategoryId = @CategoryId)
    ORDER BY UnitsReservedToday DESC, o.CreatedAt DESC;";

            using SqlCommand command =
                new SqlCommand(query, connection);

            // Sends the chosen category to SQL, or NULL if all offers should be shown.
            command.Parameters.AddWithValue("@CategoryId", (object?)categoryId ?? DBNull.Value);

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                Offer offer = new Offer
                {
                    OfferId = reader.GetInt32(
                        reader.GetOrdinal("OfferId")),

                    ProductName = reader["ProductName"].ToString()!,

                    Description = reader["Description"].ToString()!,

                    ImageUrl = reader["ImageUrl"].ToString()!,

                    ShopName = reader["ShopName"].ToString()!,

                    Price = reader.GetDecimal(
                        reader.GetOrdinal("Price")),

                    IsActive = reader.GetBoolean(
                        reader.GetOrdinal("IsActive")),

                    PickupPoint = reader["PickupPoint"].ToString()!,

                    // Retrieves the pickup start date and time, handling NULL values.
                    PickupStartDateTime = reader.IsDBNull(
                        reader.GetOrdinal("PickupStartDateTime"))
                        ? null
                        : reader.GetDateTime(
                            reader.GetOrdinal("PickupStartDateTime")),

                    // Retrieves the pickup end date and time, handling NULL values.
                    PickupEndDateTime = reader.IsDBNull(
                        reader.GetOrdinal("PickupEndDateTime"))
                        ? null
                        : reader.GetDateTime(
                            reader.GetOrdinal("PickupEndDateTime")),

                    OriginalPrice = reader.GetDecimal(
                        reader.GetOrdinal("OriginalPrice")),

                    Quantity = reader.GetInt32(
                        reader.GetOrdinal("Quantity")),

                    QuantityLeft = reader.GetInt32(
                        reader.GetOrdinal("QuantityLeft")),

                    CreatedAt = reader.GetDateTime(
                        reader.GetOrdinal("CreatedAt")),

                    UnitsReservedToday = reader.GetInt32(
                        reader.GetOrdinal("UnitsReservedToday")),

                    // Category can be NULL if the offer has no category.
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("CategoryId")),

                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CategoryName"))
                };

                offers.Add(offer);
            }

            return offers;
        }

        /// <summary>
        /// Retrieves a specific offer from the database using its ID.
        /// </summary>
        /// <param name="offerId">The unique ID of the offer to retrieve.</param>
        /// <returns>
        /// The matching offer if found; otherwise, null.
        /// </returns>
        public async Task<Offer?> GetOfferByIdAsync(int offerId)
        {
            Offer? foundOffer = null;

            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            string query = """
                SELECT OfferId, ProductName, Description,
                ImageUrl, ShopName, Price, IsActive,
                PickupPoint, PickupStartDateTime, PickupEndDateTime,
                OriginalPrice, Quantity, QuantityLeft, CreatedAt
                FROM JaTakOffers
                WHERE OfferId = @OfferId
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            SqlParameter idParam =
                new SqlParameter("@OfferId", offerId);

            command.Parameters.Add(idParam);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                foundOffer = new Offer
                {
                    OfferId = reader.GetInt32(
                        reader.GetOrdinal("OfferId")),

                    ProductName = reader["ProductName"].ToString()!,

                    Description = reader["Description"].ToString()!,

                    ImageUrl = reader["ImageUrl"].ToString()!,

                    ShopName = reader["ShopName"].ToString()!,

                    Price = reader.GetDecimal(
                        reader.GetOrdinal("Price")),

                    IsActive = reader.GetBoolean(
                        reader.GetOrdinal("IsActive")),

                    PickupPoint = reader["PickupPoint"].ToString()!,

                    // Retrieves the pickup start date and time, handling NULL values.
                    PickupStartDateTime = reader.IsDBNull(
                        reader.GetOrdinal("PickupStartDateTime"))
                        ? null
                        : reader.GetDateTime(
                            reader.GetOrdinal("PickupStartDateTime")),

                    // Retrieves the pickup end date and time, handling NULL values.
                    PickupEndDateTime = reader.IsDBNull(
                        reader.GetOrdinal("PickupEndDateTime"))
                        ? null
                        : reader.GetDateTime(
                            reader.GetOrdinal("PickupEndDateTime")),

                    OriginalPrice = reader.GetDecimal(
                        reader.GetOrdinal("OriginalPrice")),

                    Quantity = reader.GetInt32(
                        reader.GetOrdinal("Quantity")),

                    QuantityLeft = reader.GetInt32(
                        reader.GetOrdinal("QuantityLeft")),

                    CreatedAt = reader.GetDateTime(
                        reader.GetOrdinal("CreatedAt"))
                };
            }

            return foundOffer;
        }

        /// <summary>
        /// Retrieves all offers belonging to a specific shop owner.
        /// </summary>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>A list of offers belonging to the specified shop owner.</returns>
        public async Task<List<Offer>> GetOffersByShopOwnerIdAsync(int shopOwnerId)
        {
            List<Offer> offers = new List<Offer>();

            using SqlConnection connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = """
                SELECT OfferId, ProductName, Description,
                ImageUrl, ShopName, Price, IsActive,
                PickupPoint, PickupStartDateTime, PickupEndDateTime,
                OriginalPrice, Quantity, QuantityLeft, CreatedAt
                FROM dbo.JaTakOffers
                WHERE ShopOwnerId = @ShopOwnerId
                ORDER BY OfferId
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                Offer offer = new Offer
                {
                    OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                    ProductName = reader["ProductName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    ImageUrl = reader["ImageUrl"].ToString()!,
                    ShopName = reader["ShopName"].ToString()!,
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    PickupPoint = reader["PickupPoint"].ToString()!,
                    PickupStartDateTime = reader.IsDBNull(reader.GetOrdinal("PickupStartDateTime"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("PickupStartDateTime")),
                    PickupEndDateTime = reader.IsDBNull(reader.GetOrdinal("PickupEndDateTime"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("PickupEndDateTime")),
                    OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft")),
                    UnitsReservedToday = reader.GetInt32(reader.GetOrdinal("UnitsReservedToday")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                };

                offers.Add(offer);
            }

            return offers;
        }


        /// <summary>
        /// Inserts a new offer into the database as a draft.
        /// </summary>
        /// <param name="offer">The offer to insert.</param>
        /// <returns>The ID of the newly created offer.</returns>
        public async Task<int> CreateOfferAsync(Offer offer)
        {
            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            string query = """
                INSERT INTO JaTakOffers
                (ProductName, Description, ImageUrl, ShopName, Price,
                IsActive, PickupPoint, PickupStartDateTime, PickupEndDateTime,
                OriginalPrice, Quantity, QuantityLeft, ShopOwnerId)
                OUTPUT INSERTED.OfferId
                VALUES
                (@ProductName, @Description, @ImageUrl, @ShopName, @Price,
                0, @PickupPoint, @PickupStartDateTime, @PickupEndDateTime,
                @OriginalPrice, @Quantity, @Quantity, @ShopOwnerId)
                """;

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductName", offer.ProductName);
            command.Parameters.AddWithValue("@Description", offer.Description);
            command.Parameters.AddWithValue("@ImageUrl", offer.ImageUrl);
            command.Parameters.AddWithValue("@ShopName", offer.ShopName);
            command.Parameters.AddWithValue("@Price", offer.Price);
            command.Parameters.AddWithValue("@PickupPoint", offer.PickupPoint);
            command.Parameters.AddWithValue("@PickupStartDateTime", offer.PickupStartDateTime);
            command.Parameters.AddWithValue("@PickupEndDateTime", offer.PickupEndDateTime);
            command.Parameters.AddWithValue("@OriginalPrice", offer.OriginalPrice);
            command.Parameters.AddWithValue("@Quantity", offer.Quantity);
            command.Parameters.AddWithValue("@ShopOwnerId", offer.ShopOwnerId);

            await connection.OpenAsync();

            int newOfferId = Convert.ToInt32(
                await command.ExecuteScalarAsync());

            return newOfferId;
        }

        /// <summary>
        /// Retrieves a specific offer that belongs to a specific shop owner.
        /// Used by the desktop app so a shop owner can only see their own offers.
        /// </summary>
        /// <param name="offerId">The ID of the offer.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>The offer if found and owned by the shop owner; otherwise, null.</returns>
        public async Task<Offer?> GetOfferByIdAndShopOwnerIdAsync(int offerId, int shopOwnerId)
        {
            Offer? foundOffer = null;

            using SqlConnection connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = """
                SELECT OfferId, ProductName, Description,
                ImageUrl, ShopName, ShopAddress, Price, IsActive,
                PickupPoint, PickupStartDateTime, PickupEndDateTime,
                OriginalPrice, Quantity, QuantityLeft
                FROM dbo.JaTakOffers
                WHERE OfferId = @OfferId AND ShopOwnerId = @ShopOwnerId
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                foundOffer = new Offer
                {
                    OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                    ProductName = reader["ProductName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    ImageUrl = reader["ImageUrl"].ToString()!,
                    ShopName = reader["ShopName"].ToString()!,
                    ShopAddress = reader.IsDBNull(reader.GetOrdinal("ShopAddress"))
                        ? null : reader.GetString(reader.GetOrdinal("ShopAddress")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    PickupPoint = reader["PickupPoint"].ToString()!,
                    PickupStartDateTime = reader.IsDBNull(reader.GetOrdinal("PickupStartDateTime"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("PickupStartDateTime")),
                    PickupEndDateTime = reader.IsDBNull(reader.GetOrdinal("PickupEndDateTime"))
                        ? null : reader.GetDateTime(reader.GetOrdinal("PickupEndDateTime")),
                    OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft"))
                };
            }

            return foundOffer;
        }

        /// <summary>
        /// Publishes a draft offer belonging to the specified shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer to publish.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>True if the offer was published; otherwise, false.</returns>
        public async Task<bool> PublishOfferAsync(int offerId, int shopOwnerId)
        {
            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = """
                UPDATE dbo.JaTakOffers
                SET IsActive = 1
                WHERE OfferId = @OfferId
                AND ShopOwnerId = @ShopOwnerId
                AND IsActive = 0
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> UpdateOfferAsync(Offer offer)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string sql = @"
                UPDATE dbo.JaTakOffers
                SET ProductName = @ProductName,
                    Description = @Description,
                    ImageUrl = @ImageUrl,
                    Price = @Price,
                    OriginalPrice = @OriginalPrice,
                    PickupPoint = @PickupPoint,
                    PickupStartDateTime = @PickupStartDateTime,
                    PickupEndDateTime = @PickupEndDateTime,
                    Quantity = @Quantity
                WHERE OfferId = @OfferId
                AND ShopOwnerId = @ShopOwnerId";

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@OfferId", offer.OfferId);
            command.Parameters.AddWithValue("@ShopOwnerId", offer.ShopOwnerId);
            command.Parameters.AddWithValue("@ProductName", offer.ProductName);
            command.Parameters.AddWithValue("@Description", offer.Description);
            command.Parameters.AddWithValue("@ImageUrl", offer.ImageUrl);
            command.Parameters.AddWithValue("@Price", offer.Price);
            command.Parameters.AddWithValue("@OriginalPrice", offer.OriginalPrice);
            command.Parameters.AddWithValue("@PickupPoint", offer.PickupPoint);
            command.Parameters.AddWithValue("@PickupStartDateTime", offer.PickupStartDateTime);
            command.Parameters.AddWithValue("@PickupEndDateTime", offer.PickupEndDateTime);
            command.Parameters.AddWithValue("@Quantity", offer.Quantity);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        /// <summary>
        /// Deletes a draft offer belonging to the specified shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer to delete.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>True if the offer was deleted; otherwise, false.</returns>
        public async Task<bool> DeleteDraftOfferAsync(int offerId, int shopOwnerId)
        {
            using SqlConnection connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            string query = """
                DELETE FROM dbo.JaTakOffers
                WHERE OfferId = @OfferId
                AND ShopOwnerId = @ShopOwnerId
                AND IsActive = 0
                """;

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }
    }
}