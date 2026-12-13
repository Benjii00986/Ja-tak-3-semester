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
    /// </summary>
    public class OfferDao : IOfferDao
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public OfferDao(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Retrieves active offers, optionally filtered by category, including
        /// the number of units reserved today.
        /// </summary>
        public async Task<List<Offer>> GetActiveOffersAsync(int? categoryId = null, string? city = null)
        {
            var offers = new List<Offer>();

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            const string query = @"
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
                    ISNULL(r.UnitsReservedToday, 0) AS UnitsReservedToday,
                    o.City
                FROM dbo.JaTakOffers AS o
                LEFT JOIN dbo.JaTakCategories AS c
                    ON c.CategoryId = o.CategoryId
                LEFT JOIN
                (
                    SELECT OfferId, SUM(Quantity) AS UnitsReservedToday
                    FROM dbo.JaTakReservations
                    WHERE ReservedAt >= CAST(GETDATE() AS date)
                      AND ReservedAt < DATEADD(day, 1, CAST(GETDATE() AS date))
                    GROUP BY OfferId
                ) AS r
                    ON r.OfferId = o.OfferId
                WHERE o.IsActive = 1
                  AND (@CategoryId IS NULL OR o.CategoryId = @CategoryId)
                  AND (@City IS NULL OR LTRIM(RTRIM(@City)) = '' OR o.City = @City)
                ORDER BY ISNULL(r.UnitsReservedToday, 0) DESC, o.CreatedAt DESC;";

            await using SqlCommand command = new(query, connection);
            command.Parameters.Add(new SqlParameter("@CategoryId", System.Data.SqlDbType.Int)
            {
                Value = categoryId.HasValue ? categoryId.Value : DBNull.Value
            });

            command.Parameters.AddWithValue("@City", string.IsNullOrWhiteSpace(city) ? DBNull.Value : city.Trim());

            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                offers.Add(new Offer
                {
                    OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                    ProductName = reader["ProductName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    ImageUrl = reader["ImageUrl"].ToString()!,
                    ShopName = reader["ShopName"].ToString()!,
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    PickupPoint = reader["PickupPoint"].ToString()!,
                    PickupStartDateTime = GetNullableDateTime(reader, "PickupStartDateTime"),
                    PickupEndDateTime = GetNullableDateTime(reader, "PickupEndDateTime"),
                    OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft")),
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("CategoryId")),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("CategoryName")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    UnitsReservedToday = reader.GetInt32(reader.GetOrdinal("UnitsReservedToday")),
                    City = reader.IsDBNull(reader.GetOrdinal("City"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("City"))
                });
            }

            return offers;
        }

        /// <summary>Retrieves an offer by its ID.</summary>
        public async Task<Offer?> GetOfferByIdAsync(int offerId)
        {
            const string query = @"
                SELECT OfferId, ProductName, Description, ImageUrl, ShopName,
                       Price, IsActive, PickupPoint, PickupStartDateTime,
                       PickupEndDateTime, OriginalPrice, Quantity, QuantityLeft, CreatedAt
                FROM dbo.JaTakOffers
                WHERE OfferId = @OfferId;";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.Add(new SqlParameter("@OfferId", System.Data.SqlDbType.Int)
            {
                Value = offerId
            });

            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new Offer
            {
                OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                ProductName = reader["ProductName"].ToString()!,
                Description = reader["Description"].ToString()!,
                ImageUrl = reader["ImageUrl"].ToString()!,
                ShopName = reader["ShopName"].ToString()!,
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                PickupPoint = reader["PickupPoint"].ToString()!,
                PickupStartDateTime = GetNullableDateTime(reader, "PickupStartDateTime"),
                PickupEndDateTime = GetNullableDateTime(reader, "PickupEndDateTime"),
                OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            };
        }

        /// <summary>Retrieves all offers belonging to a shop owner.</summary>
        public async Task<List<Offer>> GetOffersByShopOwnerIdAsync(int shopOwnerId)
        {
            var offers = new List<Offer>();
            const string query = @"
                SELECT OfferId, ProductName, Description, ImageUrl, ShopName,
                       Price, IsActive, PickupPoint, PickupStartDateTime,
                       PickupEndDateTime, OriginalPrice, Quantity, QuantityLeft, 
                       CreatedAt, City, ShopAddress, CategoryId
                FROM dbo.JaTakOffers
                WHERE ShopOwnerId = @ShopOwnerId
                ORDER BY OfferId;";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.Add(new SqlParameter("@ShopOwnerId", System.Data.SqlDbType.Int)
            {
                Value = shopOwnerId
            });

            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                offers.Add(new Offer
                {
                    OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                    ProductName = reader["ProductName"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    ImageUrl = reader["ImageUrl"].ToString()!,
                    ShopName = reader["ShopName"].ToString()!,
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                    PickupPoint = reader["PickupPoint"].ToString()!,
                    PickupStartDateTime = GetNullableDateTime(reader, "PickupStartDateTime"),
                    PickupEndDateTime = GetNullableDateTime(reader, "PickupEndDateTime"),
                    OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    City = reader.IsDBNull(reader.GetOrdinal("City"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("City")),
                    ShopAddress = reader.IsDBNull(reader.GetOrdinal("ShopAddress"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("ShopAddress")),
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("CategoryId")),
                });
            }

            return offers;
        }

        /// <summary>Creates a new offer as an unpublished draft.</summary>
        public async Task<int> CreateOfferAsync(Offer offer)
        {
            const string query = @"
                INSERT INTO dbo.JaTakOffers
                    (ProductName, Description, ImageUrl, ShopName, ShopAddress, Price, IsActive,
                     PickupPoint, PickupStartDateTime, PickupEndDateTime, OriginalPrice,
                     Quantity, QuantityLeft, ShopOwnerId, CategoryId, City)
                OUTPUT INSERTED.OfferId
                VALUES
                    (@ProductName, @Description, @ImageUrl, @ShopName, @ShopAddress, @Price, 0,
                     @PickupPoint, @PickupStartDateTime, @PickupEndDateTime, @OriginalPrice,
                     @Quantity, @Quantity, @ShopOwnerId, @CategoryId, @City);";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@ProductName", offer.ProductName);
            command.Parameters.AddWithValue("@Description", offer.Description);
            command.Parameters.AddWithValue("@ImageUrl", offer.ImageUrl);
            command.Parameters.AddWithValue("@ShopName", offer.ShopName);
            command.Parameters.AddWithValue("@ShopAddress", offer.ShopAddress);
            command.Parameters.AddWithValue("@Price", offer.Price);
            command.Parameters.AddWithValue("@PickupPoint", offer.PickupPoint);
            command.Parameters.Add(new SqlParameter("@PickupStartDateTime", System.Data.SqlDbType.DateTime2)
            {
                Value = (object?)offer.PickupStartDateTime ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@PickupEndDateTime", System.Data.SqlDbType.DateTime2)
            {
                Value = (object?)offer.PickupEndDateTime ?? DBNull.Value
            });
            command.Parameters.AddWithValue("@OriginalPrice", offer.OriginalPrice);
            command.Parameters.AddWithValue("@Quantity", offer.Quantity);
            command.Parameters.AddWithValue("@ShopOwnerId", offer.ShopOwnerId);
            command.Parameters.AddWithValue("@CategoryId", (object?)offer.CategoryId ?? DBNull.Value);
            command.Parameters.AddWithValue("@City", string.IsNullOrWhiteSpace(offer.City) ? DBNull.Value : offer.City.Trim());

            object? result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        /// <summary>Retrieves an offer only if it belongs to the specified owner.</summary>
        public async Task<Offer?> GetOfferByIdAndShopOwnerIdAsync(int offerId, int shopOwnerId)
        {
            const string query = @"
                SELECT OfferId, ProductName, Description, ImageUrl, ShopName, ShopAddress,
                       Price, IsActive, PickupPoint, PickupStartDateTime, PickupEndDateTime,
                       OriginalPrice, Quantity, QuantityLeft, City, CategoryId
                FROM dbo.JaTakOffers
                WHERE OfferId = @OfferId AND ShopOwnerId = @ShopOwnerId;";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);

            await using SqlDataReader reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new Offer
            {
                OfferId = reader.GetInt32(reader.GetOrdinal("OfferId")),
                ProductName = reader["ProductName"].ToString()!,
                Description = reader["Description"].ToString()!,
                ImageUrl = reader["ImageUrl"].ToString()!,
                ShopName = reader["ShopName"].ToString()!,
                ShopAddress = reader.IsDBNull(reader.GetOrdinal("ShopAddress"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ShopAddress")),
                Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                PickupPoint = reader["PickupPoint"].ToString()!,
                PickupStartDateTime = GetNullableDateTime(reader, "PickupStartDateTime"),
                PickupEndDateTime = GetNullableDateTime(reader, "PickupEndDateTime"),
                OriginalPrice = reader.GetDecimal(reader.GetOrdinal("OriginalPrice")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                QuantityLeft = reader.GetInt32(reader.GetOrdinal("QuantityLeft")),
                City = reader.IsDBNull(reader.GetOrdinal("City"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("City")),
                CategoryId = reader.IsDBNull(reader.GetOrdinal("CategoryId"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("CategoryId")),
            };
        }

        /// <summary>Publishes a draft belonging to the specified shop owner.</summary>
        public async Task<bool> PublishOfferAsync(int offerId, int shopOwnerId)
        {
            const string query = @"
                UPDATE dbo.JaTakOffers
                SET IsActive = 1
                WHERE OfferId = @OfferId
                  AND ShopOwnerId = @ShopOwnerId
                  AND IsActive = 0;";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        /// <summary>
        /// Updates an offer while preserving the number of already-reserved units.
        /// Rejects a new total quantity below the already-reserved amount.
        /// </summary>
        public async Task<bool> UpdateOfferAsync(Offer offer)
        {
            const string query = @"
                UPDATE dbo.JaTakOffers
                SET ProductName = @ProductName,
                    Description = @Description,
                    ImageUrl = @ImageUrl,
                    Price = @Price,
                    OriginalPrice = @OriginalPrice,
                    PickupPoint = @PickupPoint,
                    PickupStartDateTime = @PickupStartDateTime,
                    PickupEndDateTime = @PickupEndDateTime,
                    QuantityLeft = @Quantity - (Quantity - QuantityLeft),
                    Quantity = @Quantity,
                    ShopAddress = @ShopAddress,
                    CategoryId = @CategoryId,
                    City = @City
                WHERE OfferId = @OfferId
                  AND ShopOwnerId = @ShopOwnerId
                  AND @Quantity >= (Quantity - QuantityLeft);";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@OfferId", offer.OfferId);
            command.Parameters.AddWithValue("@ShopOwnerId", offer.ShopOwnerId);
            command.Parameters.AddWithValue("@ProductName", offer.ProductName);
            command.Parameters.AddWithValue("@Description", offer.Description);
            command.Parameters.AddWithValue("@ImageUrl", offer.ImageUrl);
            command.Parameters.AddWithValue("@Price", offer.Price);
            command.Parameters.AddWithValue("@OriginalPrice", offer.OriginalPrice);
            command.Parameters.AddWithValue("@PickupPoint", offer.PickupPoint);
            command.Parameters.AddWithValue("@ShopAddress", offer.ShopAddress ?? string.Empty);
            command.Parameters.AddWithValue("@CategoryId", (object?)offer.CategoryId ?? DBNull.Value);
            command.Parameters.AddWithValue("@City", offer.City ?? string.Empty);
            command.Parameters.Add(new SqlParameter("@PickupStartDateTime", System.Data.SqlDbType.DateTime2)
            {
                Value = (object?)offer.PickupStartDateTime ?? DBNull.Value
            });
            command.Parameters.Add(new SqlParameter("@PickupEndDateTime", System.Data.SqlDbType.DateTime2)
            {
                Value = (object?)offer.PickupEndDateTime ?? DBNull.Value
            });
            command.Parameters.AddWithValue("@Quantity", offer.Quantity);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        /// <summary>Deletes an unpublished draft owned by the specified shop owner.</summary>
        public async Task<bool> DeleteDraftOfferAsync(int offerId, int shopOwnerId)
        {
            const string query = @"
                DELETE FROM dbo.JaTakOffers
                WHERE OfferId = @OfferId
                  AND ShopOwnerId = @ShopOwnerId
                  AND IsActive = 0;";

            await using SqlConnection connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();
            await using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@OfferId", offerId);
            command.Parameters.AddWithValue("@ShopOwnerId", shopOwnerId);
            return await command.ExecuteNonQueryAsync() > 0;
        }

        private static DateTime? GetNullableDateTime(SqlDataReader reader, string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);
            return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
        }
    }
}
