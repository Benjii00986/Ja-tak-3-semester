using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 20-11-2026

namespace JaTak.BusinessLogic.Services
{
    /// <summary>
    /// Provides business logic for retrieving offers.
    /// Acts as an intermediary between the application and the OfferDao.
    /// </summary>
    public class OfferService : IOfferService
    {
        private readonly IOfferDao _offerDao;

        /// <summary>
        /// Initializes a new instance of the OfferService class.
        /// </summary>
        /// <param name="offerDao">
        /// The DAO responsible for accessing offer data.
        /// </param>
        public OfferService(IOfferDao offerDao)
        {
            _offerDao = offerDao;
        }

        /// <summary>
        /// Retrieves all currently active offers.
        /// </summary>
        /// <returns>
        /// A list containing all active offers.
        /// </returns>
        public async Task<List<Offer>> GetActiveOffersAsync(int? categoryId = null, string? city = null)
        {
            return await _offerDao.GetActiveOffersAsync(categoryId, city);
        }

        /// <summary>
        /// Retrieves an offer using its unique ID.
        /// </summary>
        /// <param name="offerId">The unique ID of the offer.</param>
        /// <returns>
        /// The offer if found; otherwise, null.
        /// </returns>
        public async Task<Offer?> GetOfferByIdAsync(int offerId)
        {
            return await
            _offerDao.GetOfferByIdAsync(offerId);
        }

        /// <summary>
        /// Retrieves all offers belonging to a specific shop owner.
        /// </summary>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>A list of offers belonging to the specified shop owner.</returns>
        public async Task<List<Offer>> GetOffersByShopOwnerIdAsync(int shopOwnerId)
        {
            return await _offerDao.GetOffersByShopOwnerIdAsync(shopOwnerId);
        }

        /// <summary>
        /// Validates a new offer and saves it as a draft.
        /// </summary>
        /// <param name="offer">The offer to create.</param>
        /// <returns>The ID of the newly created offer.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the offer contains missing or invalid values.
        /// </exception>
        public async Task<int> CreateOfferAsync(Offer offer)
        {
            if (string.IsNullOrWhiteSpace(offer.ShopName))
            {
                throw new ArgumentException("ShopName is required.");
            }

            if (string.IsNullOrWhiteSpace(offer.ProductName))
            {
                throw new ArgumentException("Produktnavn skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(offer.PickupPoint))
            {
                throw new ArgumentException("Afhentningssted skal udfyldes.");
            }

            if (offer.OriginalPrice <= 0 || offer.Price <= 0)
            {
                throw new ArgumentException("Priserne skal være større end 0.");
            }

            if (offer.Price >= offer.OriginalPrice)
            {
                throw new ArgumentException("Tilbudsprisen skal være lavere end normalprisen.");
            }

            if (offer.Quantity <= 0)
            {
                throw new ArgumentException("Antal skal være mindst 1.");
            }

            if (offer.PickupStartDateTime == null || offer.PickupEndDateTime == null)
            {
                throw new ArgumentException("Afhentningstidspunkt skal udfyldes.");
            }

            if (offer.PickupEndDateTime <= offer.PickupStartDateTime)
            {
                throw new ArgumentException("Sluttidspunktet skal være efter starttidspunktet.");
            }

            if (string.IsNullOrWhiteSpace(offer.ShopAddress))
            {
                throw new ArgumentException("Butiksadresse skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(offer.City))
            {
                throw new ArgumentException("By skal udfyldes");
            }

            // Description and image are optional, so empty values are saved as empty text.
            if (offer.Description == null)
            {
                offer.Description = string.Empty;
            }

            if (offer.ImageUrl == null)
            {
                offer.ImageUrl = string.Empty;
            }

            return await _offerDao.CreateOfferAsync(offer);
        }

        /// <summary>
        /// Retrieves a specific offer that belongs to a specific shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>The offer if found and owned by the shop owner; otherwise, null.</returns>
        public async Task<Offer?> GetShopOwnerOfferByIdAsync(int offerId, int shopOwnerId)
        {
            return await _offerDao.GetOfferByIdAndShopOwnerIdAsync(offerId, shopOwnerId);
        }

        /// <summary>
        /// Validates and publishes a draft offer belonging to a shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer to publish.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>True if the offer was published; otherwise, false.</returns>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when the offer does not exist or does not belong to the shop owner.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the offer is already published or contains invalid information.
        /// </exception>
        public async Task<bool> PublishOfferAsync(int offerId, int shopOwnerId)
        {
            Offer? offer =
                await _offerDao.GetOfferByIdAndShopOwnerIdAsync(offerId, shopOwnerId);

            if (offer == null)
            {
                throw new KeyNotFoundException(
                    "Tilbuddet blev ikke fundet.");
            }

            if (offer.IsActive)
            {
                throw new InvalidOperationException(
                    "Tilbuddet er allerede publiceret.");
            }

            if (string.IsNullOrWhiteSpace(offer.ProductName) ||
                string.IsNullOrWhiteSpace(offer.Description) ||
                string.IsNullOrWhiteSpace(offer.ImageUrl) ||
                string.IsNullOrWhiteSpace(offer.PickupPoint) ||
                offer.Price <= 0 ||
                offer.OriginalPrice <= offer.Price ||
                offer.Quantity <= 0 ||
                offer.PickupStartDateTime == null ||
                offer.PickupEndDateTime == null ||
                offer.PickupEndDateTime <= offer.PickupStartDateTime)
            {
                throw new InvalidOperationException("Tilbuddet mangler gyldige oplysninger og kan ikke publiceres.");
            }

            return await _offerDao.PublishOfferAsync(offerId, shopOwnerId);
        }

        /// <summary>
        /// Validates and updates an existing offer belonging to a shop owner.
        /// </summary>
        /// <param name="offer">
        /// The offer containing the updated information.
        /// </param>
        /// <param name="shopOwnerId">
        /// The ID of the shop owner who owns the offer.
        /// </param>
        /// <returns>
        /// True if the offer was successfully updated; otherwise, false.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the offer is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when one or more offer fields are invalid.
        /// </exception>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when the offer does not exist or does not belong
        /// to the specified shop owner.
        /// </exception>
        public async Task<bool> UpdateOfferAsync(Offer offer, int shopOwnerId)
        {
            if (offer == null)
            {
                throw new ArgumentNullException(nameof(offer));
            }

            if (string.IsNullOrWhiteSpace(offer.ShopAddress))
            {
                throw new InvalidOperationException("Butiksadresse skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(offer.City))
            {
                throw new InvalidOperationException("By skal udfyldes.");
            }

            if (!offer.CategoryId.HasValue)
            {
                throw new InvalidOperationException("Kategori skal vælges.");
            }

            if (string.IsNullOrWhiteSpace(offer.ProductName))
            {
                throw new InvalidOperationException("Produktnavn skal udfyldes.");
            }

            if (string.IsNullOrWhiteSpace(offer.Description))
            {
                throw new InvalidOperationException("Beskrivelse skal udfyldes.");
            }

            if (offer.Price <= 0)
            {
                throw new InvalidOperationException("Tilbudsprisen skal være større end 0.");
            }

            if (offer.OriginalPrice <= 0)
            {
                throw new InvalidOperationException("Normalprisen skal være større end 0.");
            }

            if (offer.Price >= offer.OriginalPrice)
            {
                throw new InvalidOperationException("Tilbudsprisen skal være lavere end normalprisen.");
            }

            if (offer.Quantity <= 0)
            {
                throw new InvalidOperationException("Antal skal være større end 0.");
            }

            if (offer.PickupEndDateTime <= offer.PickupStartDateTime)
            {
                throw new InvalidOperationException("Afhentning slut skal være efter afhentning start.");
            }

            Offer? existingOffer =
                await _offerDao.GetOfferByIdAndShopOwnerIdAsync(
                    offer.OfferId,
                    shopOwnerId);

            if (existingOffer == null)
            {
                throw new KeyNotFoundException("Tilbuddet blev ikke fundet.");
            }

            offer.ShopOwnerId = shopOwnerId;

            return await _offerDao.UpdateOfferAsync(offer);
        }

        /// <summary>
        /// Deletes a draft offer belonging to a shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer to delete.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>True if the offer was deleted; otherwise, false.</returns>
        /// <exception cref="KeyNotFoundException">
        /// Thrown when the offer does not exist or does not belong to the shop owner.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the offer is published and therefore cannot be deleted.
        /// </exception>
        public async Task<bool> DeleteDraftOfferAsync(int offerId, int shopOwnerId)
        {
            Offer? offer =
                await _offerDao.GetOfferByIdAndShopOwnerIdAsync(offerId, shopOwnerId);

            if (offer == null)
            {
                throw new KeyNotFoundException(
                    "Tilbuddet blev ikke fundet.");
            }

            if (offer.IsActive)
            {
                throw new InvalidOperationException(
                    "Publicerede tilbud kan ikke slettes.");
            }

            return await _offerDao.DeleteDraftOfferAsync(offerId, shopOwnerId);
        }
    }
}