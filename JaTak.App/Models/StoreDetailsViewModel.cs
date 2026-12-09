// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 09-12-2026

namespace JaTak.App.Models
{
    /// <summary>
    /// Contains a store and its active offers for the store page.
    /// </summary>
    public class StoreDetailsViewModel
    {
        public StoreViewModel Store { get; set; } = new StoreViewModel();

        public List<OfferViewModel> Offers { get; set; } = new List<OfferViewModel>();
    }
}