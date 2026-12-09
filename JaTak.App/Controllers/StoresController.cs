using JaTak.App.Models;
using JaTak.App.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 09-12-2026

namespace JaTak.App.Controllers
{
    /// <summary>
    /// Handles the pages for viewing stores and their offers.
    /// </summary>
    public class StoresController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StoresController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            List<StoreViewModel> stores = TestStoreData.GetAll();

            return View(stores);
        }

        public async Task<IActionResult> Details(int id)
        {
            StoreViewModel? store = TestStoreData.GetById(id);

            if (store == null)
            {
                return NotFound();
            }

            HttpClient client = _httpClientFactory.CreateClient("JaTakApi");

            List<OfferViewModel>? offers =
                await client.GetFromJsonAsync<List<OfferViewModel>>("api/Offers");

            StoreDetailsViewModel model = new StoreDetailsViewModel
            {
                Store = store,
                Offers = (offers ?? new List<OfferViewModel>())
                    .Where(offer => offer.ShopName == store.Name)
                    .ToList()
            };

            return View(model);
        }
    }
}