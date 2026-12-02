namespace JaTak.DataAccess.Models
{
    /// <summary>
    /// Contains the basic information displayed in a reservation overview.
    /// </summary>
    public class ReservationOverview
    {
        public int ReservationId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public string ShopName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public DateTime? PickupStartDateTime { get; set; }

        public DateTime? PickupEndDateTime { get; set; }

        public bool IsCompleted { get; set; }
    }
}