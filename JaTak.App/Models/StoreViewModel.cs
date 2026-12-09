// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 09-12-2026

namespace JaTak.App.Models
{
    /// <summary>
    /// Represents a store displayed in the application's user interface.
    /// Uses predefined test data until stores are saved in the database.
    /// </summary>
    public class StoreViewModel
    {
        public int StoreId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;
    }
}