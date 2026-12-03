using JaTak.BusinessLogic.Services;
using JaTak.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.DataAccess.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 20-11-2026

namespace JaTak.WebApi.Controllers
{

    /// <summary>
    /// Handles HTTP requests related to offers.
    /// Provides endpoints for retrieving active offers and individual offer details.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OffersController : ControllerBase
    {
        private readonly IOfferService _offerService;

        private const int TestShopOwnerId = 1;

        /// <summary>
        /// Initializes a new instance of the OffersController class.
        /// </summary>
        /// <param name="offerService">
        /// Service responsible for retrieving offer data.
        /// </param>
        public OffersController(IOfferService offerService)
        {
            _offerService = offerService;
        }

        /// <summary>
        /// Retrieves all active offers.
        /// Converts the offers into DTOs before returning them.
        /// </summary>
        /// <returns>
        /// HTTP 200 OK with a list of active offers.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<OfferDto>>> GetActiveOffers()
        {
            var offers = await _offerService.GetActiveOffersAsync();

            var offerDtos = offers.Select(offer => new OfferDto
            {
                OfferId = offer.OfferId,
                ProductName = offer.ProductName,
                Description = offer.Description,
                ImageUrl = offer.ImageUrl,
                ShopName = offer.ShopName,
                Price = offer.Price,
                PickupPoint = offer.PickupPoint,
                PickupStartDateTime = offer.PickupStartDateTime,
                PickupEndDateTime = offer.PickupEndDateTime,
                OriginalPrice = offer.OriginalPrice,
                Quantity = offer.Quantity,
                QuantityLeft = offer.QuantityLeft,
            }).ToList();

            return Ok(offerDtos);
        }

        /// <summary>
        /// Retrieves the details of a specific offer using its ID.
        /// </summary>
        /// <param name="id">The unique ID of the requested offer.</param>
        /// <returns>
        /// HTTP 200 OK with the offer details if found;
        /// otherwise, HTTP 404 Not Found.
        /// </returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<OfferDto>> GetOfferById(int id)
        {
            var offer = await _offerService.GetOfferByIdAsync(id);

            if (offer == null)
            {
                return NotFound();
            }

            var offerDto = new OfferDto
            {
                OfferId = offer.OfferId,
                ProductName = offer.ProductName,
                Description = offer.Description,
                ImageUrl = offer.ImageUrl,
                ShopName = offer.ShopName,
                Price = offer.Price,
                PickupPoint = offer.PickupPoint,
                PickupStartDateTime = offer.PickupStartDateTime,
                PickupEndDateTime = offer.PickupEndDateTime,
                OriginalPrice = offer.OriginalPrice,
                Quantity = offer.Quantity,
                QuantityLeft = offer.QuantityLeft
            };

            return Ok(offerDto);
        }

        /// <summary>
        /// Retrieves all offers belonging to a specific shop owner.
        /// </summary>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>
        /// HTTP 200 OK with a list of the shop owner's offers.
        /// </returns>
        [HttpGet("shop-owner/{shopOwnerId}")]
        public async Task<ActionResult<List<OfferDto>>> GetOffersByShopOwnerId(int shopOwnerId)
        {
            var offers = await _offerService.GetOffersByShopOwnerIdAsync(shopOwnerId);

            var offerDtos = offers.Select(offer => new OfferDto
            {
                OfferId = offer.OfferId,
                ProductName = offer.ProductName,
                Description = offer.Description,
                ImageUrl = offer.ImageUrl,
                ShopName = offer.ShopName,
                Price = offer.Price,
                PickupPoint = offer.PickupPoint,
                PickupStartDateTime = offer.PickupStartDateTime,
                PickupEndDateTime = offer.PickupEndDateTime,
                OriginalPrice = offer.OriginalPrice,
                Quantity = offer.Quantity,
                QuantityLeft = offer.QuantityLeft
            }).ToList();

            return Ok(offerDtos);
        }

        /// <summary>
        /// Creates a new offer as a draft for the test shop owner.
        /// </summary>
        /// <param name="createOfferDto">The offer data sent from the desktop app.</param>
        /// <returns>
        /// HTTP 201 Created with the ID of the new offer,
        /// or HTTP 400 Bad Request if the offer contains invalid values.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> CreateOffer(CreateOfferDto createOfferDto)
        {
            var offer = new Offer
            {
                ProductName = createOfferDto.ProductName,
                Description = createOfferDto.Description,
                ImageUrl = createOfferDto.ImageUrl,
                ShopName = createOfferDto.ShopName,
                Price = createOfferDto.Price,
                OriginalPrice = createOfferDto.OriginalPrice,
                PickupPoint = createOfferDto.PickupPoint,
                Quantity = createOfferDto.Quantity,
                PickupStartDateTime = createOfferDto.PickupStartDateTime,
                PickupEndDateTime = createOfferDto.PickupEndDateTime,
                ShopOwnerId = TestShopOwnerId
            };

            try
            {
                int newOfferId = await _offerService.CreateOfferAsync(offer);

                return StatusCode(StatusCodes.Status201Created, new { offerId = newOfferId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}