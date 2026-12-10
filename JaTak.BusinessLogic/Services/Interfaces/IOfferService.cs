using JaTak.DataAccess.Models;

namespace JaTak.BusinessLogic.Services.Interfaces
{
    public interface IOfferService
    {
        Task<List<Offer>> GetActiveOffersAsync(int? categoryId = null, string? city = null);

        Task<Offer?> GetOfferByIdAsync(int offerId);

        Task<List<Offer>> GetOffersByShopOwnerIdAsync(int shopOwnerId);

        Task<int> CreateOfferAsync(Offer offer);

        Task<Offer?> GetShopOwnerOfferByIdAsync(int offerId, int shopOwnerId);

        Task<bool> PublishOfferAsync(int offerId, int shopOwnerId);

        Task<bool> UpdateOfferAsync(Offer offer, int shopOwnerId);

        Task<bool> DeleteDraftOfferAsync(int offerId, int shopOwnerId);

    }
}