// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.DataAccess.Models
{
    /// <summary>
    /// Represents a product category that Ja Tak offers can belong to.
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
    }
}