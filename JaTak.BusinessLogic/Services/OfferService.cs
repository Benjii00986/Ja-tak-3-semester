using JaTak.DataAccess.Models;
using JaTak.DataAccess.Dao.Interfaces;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 20-11-2026

namespace JaTak.BusinessLogic.Services
{
    /// <summary>
    /// Provides business logic for retrieving offers.
    /// Acts as an intermediary between the application and the OfferDao.
    /// </summary>
    public class OfferService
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
        public async Task<List<Offer>> GetActiveOffersAsync()
        {
            return await _offerDao.GetActiveOffersAsync();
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
    }
}