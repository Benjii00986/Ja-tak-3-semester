using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.DataAccess.Models;
using JaTak.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;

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

        private readonly IWebHostEnvironment _environment;

        private readonly IJaTakUserService _jaTakUserService;

        private const int TestShopOwnerId = 1;

        /// <summary>
        /// Initializes a new instance of the OffersController class.
        /// </summary>
        /// <param name="offerService">
        /// Service responsible for retrieving offer data.
        /// </param>
        public OffersController(
            IOfferService offerService,
            IWebHostEnvironment environment,
            IJaTakUserService jaTakUserService)
        {
            _offerService = offerService;
            _environment = environment;
            _jaTakUserService = jaTakUserService;
        }

        /// <summary>
        /// Retrieves all active offers.
        /// Converts the offers into DTOs before returning them.
        /// </summary>
        /// <param name="categoryId">Optional category ID used to filter the offers.</param>
        /// <returns>
        /// HTTP 200 OK with a list of active offers.
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<List<OfferDto>>> GetActiveOffers([FromQuery] int? categoryId, [FromQuery] string? city)
        {
            var offers = await _offerService.GetActiveOffersAsync(categoryId, city);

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
                CategoryId = offer.CategoryId,
                CategoryName = offer.CategoryName,
                CreatedAt = offer.CreatedAt,
                UnitsReservedToday = offer.UnitsReservedToday,
                City = offer.City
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
                QuantityLeft = offer.QuantityLeft,
                City = offer.City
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
                IsActive = offer.IsActive,
                PickupPoint = offer.PickupPoint,
                PickupStartDateTime = offer.PickupStartDateTime,
                PickupEndDateTime = offer.PickupEndDateTime,
                OriginalPrice = offer.OriginalPrice,
                Quantity = offer.Quantity,
                QuantityLeft = offer.QuantityLeft,
                City = offer.City,
                ShopAddress = offer.ShopAddress,
                CategoryId = offer.CategoryId,
            }).ToList();

            return Ok(offerDtos);
        }

        /// <summary>
        /// Retrieves a specific offer that belongs to a specific shop owner.
        /// </summary>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <param name="offerId">The ID of the offer.</param>
        /// <returns>
        /// HTTP 200 OK with the offer details if found and owned by the shop owner;
        /// otherwise, HTTP 404 Not Found.
        /// </returns>
        [HttpGet("shop-owner/{shopOwnerId}/{offerId}")]
        public async Task<ActionResult<OfferDto>> GetShopOwnerOfferById(int shopOwnerId, int offerId)
        {
            var offer = await _offerService.GetShopOwnerOfferByIdAsync(offerId, shopOwnerId);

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
                ShopAddress = offer.ShopAddress,
                Price = offer.Price,
                PickupPoint = offer.PickupPoint,
                PickupStartDateTime = offer.PickupStartDateTime,
                PickupEndDateTime = offer.PickupEndDateTime,
                OriginalPrice = offer.OriginalPrice,
                Quantity = offer.Quantity,
                QuantityLeft = offer.QuantityLeft,
                IsActive = offer.IsActive,
                City = offer.City
            };

            return Ok(offerDto);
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
                CategoryId = createOfferDto.CategoryId,
                ShopOwnerId = TestShopOwnerId,
                City = createOfferDto.City,
                ShopAddress = createOfferDto.ShopAddress,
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

        /// <summary>
        /// Uploads a product image and saves it in the API's images folder.
        /// </summary>
        /// <param name="image">The image file sent from the desktop app.</param>
        /// <returns>
        /// HTTP 201 Created with the saved file name,
        /// or HTTP 400 Bad Request if the file is missing or not an image.
        /// </returns>
        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                return BadRequest(new { message = "Der er ikke valgt et billede." });
            }

            string extension = Path.GetExtension(image.FileName).ToLower();

            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                return BadRequest(new { message = "Billedet skal være en .jpg- eller .png-fil." });
            }

            string fileName = Guid.NewGuid() + extension;
            string filePath = Path.Combine(_environment.WebRootPath, "images", fileName);

            using FileStream stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return StatusCode(StatusCodes.Status201Created, new ImageUploadDto { FileName = fileName });
        }

        /// <summary>
        /// Publishes a draft offer belonging to the development test shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer to publish.</param>
        /// <returns>Result of the publishing operation.</returns>
        [HttpPut("{offerId:int}/publish")]
        public async Task<IActionResult> PublishOffer(int offerId)
        {
            // Temporary test setup: use the test shop owner's database ID.
            int shopOwnerId = 1;

            try
            {
                bool published = await _offerService.PublishOfferAsync(
                    offerId,
                    shopOwnerId);

                if (!published)
                {
                    return NotFound(new
                    {
                        message = "Tilbuddet kunne ikke publiceres."
                    });
                }

                return Ok(new
                {
                    message = "Tilbuddet er nu publiceret."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    message = "Tilbuddet blev ikke fundet."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Deletes a draft offer belonging to the development test shop owner.
        /// </summary>
        [HttpDelete("{offerId:int}/draft")]
        public async Task<IActionResult> DeleteDraftOffer(int offerId)
        {
            int shopOwnerId = 1; // Temporary test setup

            try
            {
                bool deleted = await _offerService.DeleteDraftOfferAsync(
                    offerId,
                    shopOwnerId);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Kladde kunne ikke slettes."
                    });
                }

                return Ok(new
                {
                    message = "Kladde slettet."
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    message = "Tilbuddet blev ikke fundet."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Updates an existing offer belonging to the development test shop owner.
        /// </summary>
        [HttpPut("{offerId:int}")]
        public async Task<IActionResult> UpdateOffer(
            int offerId,
            [FromBody] OfferDto offerDto)
        {
            if (offerId != offerDto.OfferId)
                return BadRequest("Offer ID mismatch.");

            int shopOwnerId = 1; // Temporary development test owner.

            try
            {
                Offer offer = new Offer
                {
                    OfferId = offerDto.OfferId,
                    ProductName = offerDto.ProductName,
                    Description = offerDto.Description,
                    ImageUrl = offerDto.ImageUrl,
                    ShopName = offerDto.ShopName,
                    Price = offerDto.Price,
                    OriginalPrice = offerDto.OriginalPrice,
                    PickupPoint = offerDto.PickupPoint,
                    PickupStartDateTime = offerDto.PickupStartDateTime,
                    PickupEndDateTime = offerDto.PickupEndDateTime,
                    Quantity = offerDto.Quantity,
                    QuantityLeft = offerDto.QuantityLeft,
                    IsActive = offerDto.IsActive,
                    ShopOwnerId = shopOwnerId,
                    City = offerDto.City,
                    ShopAddress = offerDto.ShopAddress,
                    CategoryId = offerDto.CategoryId,
                };

                bool updated = await _offerService.UpdateOfferAsync(
                    offer,
                    shopOwnerId);

                if (!updated)
                    return NotFound("Tilbuddet kunne ikke opdateres.");

                return Ok(new
                {
                    message = "Tilbuddet er blevet opdateret."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}