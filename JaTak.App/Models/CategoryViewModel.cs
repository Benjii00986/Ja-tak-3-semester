// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 09-12-2026

namespace JaTak.App.Models
{
    /// <summary>
    /// Represents a category shown on the offers page.
    /// </summary>
    public class CategoryViewModel
    {
        /// <summary>
        /// Gets or sets the unique ID of the category.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the category.
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;
    }
}
