using System.Net;
using JaTak.App.Models;
using JaTak.App.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 24-11-2026

namespace JaTak.App.Controllers
{
    /// <summary>
    /// Handles requests related to offers in the MVC application.
    /// Retrieves offers and forwards reservation requests to the Web API.
    /// </summary>
    public class OffersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly UserApiService _userApiService;
        private readonly ILogger<OffersController> _logger;

        public OffersController(
            IHttpClientFactory httpClientFactory,
            UserApiService userApiService,
            ILogger<OffersController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _userApiService = userApiService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves active offers and groups them into homepage sections.
        /// If a category is selected, only offers in that category are retrieved.
        /// Synchronizes the authenticated user with the API.
        /// </summary>
        /// <param name="categoryId">Optional category ID used to filter the offers.</param>
        /// <param name="city"> Optional city name used to filter the offers.</param>
        public async Task<IActionResult> Index(int? categoryId, string? city)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                try
                {
                    var user = await _userApiService.GetCurrentUserAsync();

                    _logger.LogInformation(
                        "User synchronization successful. UserId: {UserId}",
                        user?.UserId);
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "User synchronization failed.");
                }
                catch (TaskCanceledException ex)
                {
                    _logger.LogError(
                        ex,
                        "User synchronization request was cancelled.");
                }
            }

            var client = _httpClientFactory.CreateClient("JaTakApi");

            var queryParams = new List<string>();
            if (categoryId.HasValue)
            {
                queryParams.Add($"categoryId={categoryId.Value}");
            }
            if (!string.IsNullOrWhiteSpace(city))
            {
                queryParams.Add($"city={Uri.EscapeDataString(city.Trim())}");
            }

            string offersUrl = queryParams.Count > 0
                ? $"api/Offers?{string.Join("&", queryParams)}"
                : "api/Offers";

            var offers = await client.GetFromJsonAsync<List<OfferViewModel>>(
                offersUrl) ?? new List<OfferViewModel>();

            var categories = await client.GetFromJsonAsync<List<CategoryViewModel>>(
                "api/Categories") ?? new List<CategoryViewModel>();

            var sections = new OfferSectionsViewModel
            {
                // Category filtering
                Categories = categories,
                SelectedCategoryId = categoryId,
                SelectedCity = string.IsNullOrWhiteSpace(city) ? null : city.Trim(),
                CategoryOffers = offers,

                // Popular offers
                PopularOffers = offers
                    .Where(o => o.QuantityLeft > 0 && o.UnitsReservedToday > 0)
                    .OrderByDescending(o => o.UnitsReservedToday)
                    .ToList(),

                // Newest offers
                NewOffers = offers
                    .Where(o => o.QuantityLeft > 0)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList(),

                // Almost sold out
                AlmostSoldOutOffers = offers
                    .Where(o => o.QuantityLeft >= 1 && o.QuantityLeft <= 5)
                    .ToList(),

                // All available offers
                AllOffers = offers
                    .Where(o => o.QuantityLeft > 0)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList()
            };

            return View(sections);
        }

        /// <summary>
        /// Creates a reservation for the authenticated user.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(
            int offerId,
            int quantity)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["LoginRequiredMessage"] =
                    "Du skal være logget ind, før du kan reservere Ja Tak-tilbud.";

                return RedirectToAction(nameof(Index));
            }

            if (quantity <= 0)
            {
                TempData["ErrorMessage"] = "Antal skal være mindst 1.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var client = _httpClientFactory.CreateClient("JaTakApi");

                var reservation = new
                {
                    OfferId = offerId,
                    Quantity = quantity
                };

                var response = await client.PostAsJsonAsync(
                    "api/Reservations",
                    reservation);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Din reservation er gennemført!";
                }
                else if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    TempData["ErrorMessage"] =
                        "Din session er udløbet. Log ind igen.";
                }
                else
                {
                    var error = await response.Content
                        .ReadFromJsonAsync<ErrorResponse>();

                    _logger.LogWarning(
                        "Reservation failed. Status: {StatusCode}",
                        response.StatusCode);

                    TempData["ErrorMessage"] =
                        error?.Message ??
                        "Reservationen kunne ikke gennemføres.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Reservation request failed.");

                TempData["ErrorMessage"] =
                    "Der opstod en fejl ved reservationen.";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Starts the Keycloak login process.
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return Challenge(
                new AuthenticationProperties
                {
                    RedirectUri = Url.Action(nameof(Index), "Offers")
                },
                "OpenIdConnect");
        }

        /// <summary>
        /// Represents an error response returned by the Web API.
        /// </summary>
        private class ErrorResponse
        {
            public string? Message { get; set; }
        }

        /// <summary>
        /// Retrieves active offers and filters them according to the selected homepage section.
        /// Displays the matching offers with a corresponding section title.
        /// </summary>
        /// <param name="section">The homepage offer section used to filter and sort offers.</param>
        /// <returns>
        /// The ShowAll view containing filtered offers, or NotFound if the section is invalid.
        /// </returns>
        [HttpGet]
        public async Task<IActionResult> ShowAll(string section)
        {
            var client = _httpClientFactory.CreateClient("JaTakApi");

            var offers = await client.GetFromJsonAsync<List<OfferViewModel>>(
                "api/Offers");

            if (offers == null)
                return NotFound();

            var filteredOffers = section switch
            {
                "popularOffers" => offers
                    .Where(o => o.QuantityLeft > 0 && o.UnitsReservedToday > 0)
                    .OrderByDescending(o => o.UnitsReservedToday)
                    .ToList(),

                "newOffers" => offers
                    .Where(o => o.QuantityLeft > 0)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList(),

                "almostSoldOutOffers" => offers
                    .Where(o => o.QuantityLeft >= 1 && o.QuantityLeft <= 5)
                    .ToList(),

                _ => null
            };

            if (filteredOffers == null)
                return NotFound();

            ViewBag.SectionTitle = section switch
            {
                "popularOffers" => "Mest populære tilbud i dag",
                "newOffers" => "Nyeste tilbud",
                "almostSoldOutOffers" => "Snart udsolgt",
                _ => "Tilbud"
            };

            return View(filteredOffers);
        }
    }
}
