// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 03-12-2026

namespace JaTak.WebApi.DTOs
{
    /// <summary>
    /// Represents the data sent from the desktop app when a shop owner creates a new offer.
    /// </summary>
    public class CreateOfferDto
    {
        public string? ProductName { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public string? ShopName { get; set; }

        public decimal Price { get; set; }

        public decimal OriginalPrice { get; set; }

        public string? PickupPoint { get; set; }

        public int Quantity { get; set; }

        public DateTime? PickupStartDateTime { get; set; }

        public DateTime? PickupEndDateTime { get; set; }

        public int? CategoryId { get; set; }

        public string? City { get; set; }

        public string? ShopAddress { get; set; }
    }
}