namespace JaTak.App.ViewModels
{
    /// <summary>
    /// Contains reservation information displayed in the reservation overview.
    /// </summary>
    public class ReservationOverviewViewModel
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