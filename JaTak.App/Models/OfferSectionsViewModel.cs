namespace JaTak.App.Models
{
    public class OfferSectionsViewModel
    {
        public List<OfferViewModel> PopularOffers { get; set; } = new();

        public List<OfferViewModel> NewOffers { get; set; } = new();

        public List<OfferViewModel> AlmostSoldOutOffers { get; set; } = new();

        public List<OfferViewModel> AllOffers { get; set; } = new();

        public List<CategoryViewModel> Categories { get; set; } = new();

        public int? SelectedCategoryId { get; set; }

        public List<OfferViewModel> CategoryOffers { get; set; } = new();

        public string? SelectedCity { get; set; }
    }
}
