namespace JaTak.App.Models
{
    public class OfferSectionsViewModel
    {
        public List<OfferViewModel> PopularOffers { get; set; } = new();

        public List<OfferViewModel> NewOffers { get; set; } = new();

        public List<OfferViewModel> AlmostSoldOutOffers { get; set; } = new();

        public List<OfferViewModel> AllOffers { get; set; } = new();
    }
}
