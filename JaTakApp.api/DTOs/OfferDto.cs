// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 20-11-2026

namespace JaTak.WebApi.DTOs
{
    /// <summary>
    /// Represents the offer data transferred from the API to the client.
    /// Contains product information, pricing and availability details.
    /// </summary>
    public class OfferDto
    {
        /// <summary>
        /// Gets or sets the unique identifier of the offer.
        /// </summary>
        public int OfferId { get; set; }

        /// <summary>
        /// Gets or sets the product name.
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the product description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the URL of the product image.
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// Gets or sets the name of the shop offering the product.
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// Gets or sets the discounted price of the product.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the pickup location for the product.
        /// Defaults to an empty string.
        /// </summary>
        public string PickupPoint { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the starting date and time for product pickup.
        /// </summary>
        public DateTime? PickupStartDateTime { get; set; }

        /// <summary>
        /// Gets or sets the ending date and time for product pickup.
        /// </summary>
        public DateTime? PickupEndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the original price before the discount.
        /// </summary>
        public decimal OriginalPrice { get; set; }

        /// <summary>
        /// Gets or sets the total quantity available in the offer.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the remaining quantity available.
        /// </summary>
        public int QuantityLeft { get; set; }

        /// <summary>
        /// Gets or sets the address of the shop.
        /// </summary>
        public string? ShopAddress { get; set; }

        /// <summary>
        /// Gets or sets whether the offer is published (true) or a draft (false).
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the ID of the offer's category.
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the name of the offer's category.
        /// </summary>
        public string? CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the creation DateTime of the offer.
        /// </summary>
        public DateTime CreatedAt { get; set; }


        /// <summary>
        /// Gets or sets the number of units reserved today for the offer.
        /// </summary>
        public int UnitsReservedToday { get; set; }

        /// <summary>
        /// Gets or sets the City.
        /// </summary>
        public string? City { get; set; }
    }
}