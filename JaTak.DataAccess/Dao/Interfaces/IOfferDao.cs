using JaTak.DataAccess.Models;

namespace JaTak.DataAccess.Dao.Interfaces
{
    /// <summary>
    /// Defines database operations related to offers.
    /// </summary>
    public interface IOfferDao
    {
        Task<List<Offer>> GetActiveOffersAsync(int? categoryId = null, string? city = null);

        Task<Offer?> GetOfferByIdAsync(int offerId);

        Task<List<Offer>> GetOffersByShopOwnerIdAsync(int shopOwnerId);

        Task<int> CreateOfferAsync(Offer offer);

        Task<Offer?> GetOfferByIdAndShopOwnerIdAsync(int offerId, int shopOwnerId);

        Task<bool> PublishOfferAsync(int offerId, int shopOwnerId);

        Task<bool> UpdateOfferAsync(Offer offer);

        Task<bool> DeleteDraftOfferAsync(int offerId, int shopOwnerId);
    }
}