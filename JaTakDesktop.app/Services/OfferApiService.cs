using JaTak.WebApi.DTOs;
using System.Net.Http.Json;

namespace JaTak.DesktopApp.Services
{
    /// <summary>
    /// Handles API requests related to shop owner offers.
    /// </summary>
    public class OfferApiService
    {
        private readonly HttpClient _httpClient;

        public OfferApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7217/")
            };
        }

        /// <summary>
        /// Retrieves all offers belonging to a specific shop owner.
        /// </summary>
        public async Task<List<OfferDto>> GetOffersByShopOwnerIdAsync(int shopOwnerId)
        {
            var offers = await _httpClient.GetFromJsonAsync<List<OfferDto>>(
                $"api/Offers/shop-owner/{shopOwnerId}");

            return offers ?? new List<OfferDto>();
        }

        /// <summary>
        /// Retrieves a specific offer belonging to a specific shop owner.
        /// </summary>
        /// <param name="offerId">The ID of the offer.</param>
        /// <param name="shopOwnerId">The ID of the shop owner.</param>
        /// <returns>The offer if found; otherwise, null.</returns>
        public async Task<OfferDto?> GetShopOwnerOfferByIdAsync(int offerId, int shopOwnerId)
        {
            HttpResponseMessage response = await _httpClient.GetAsync(
                $"api/Offers/shop-owner/{shopOwnerId}/{offerId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<OfferDto>();
        }

        /// <summary>
        /// Retrieves all categories the shop owner can choose from.
        /// </summary>
        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _httpClient.GetFromJsonAsync<List<CategoryDto>>(
                "api/Categories");

            return categories ?? new List<CategoryDto>();
        }

        public async Task<bool> CreateOfferAsync(CreateOfferDto offer)
        {
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/Offers", offer);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Updates an existing offer.
        /// </summary>
        public async Task<bool> UpdateOfferAsync(OfferDto offer)
        {
            HttpResponseMessage response = await _httpClient.PutAsJsonAsync(
                $"api/Offers/{offer.OfferId}",
                offer);

            return response.IsSuccessStatusCode;
        }
        public async Task<bool> DeleteDraftOfferAsync(int offerId)
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync(
                $"api/Offers/{offerId}/draft");

            return response.IsSuccessStatusCode;
        }

        public async Task<string?> UploadImageAsync(string filePath)
        {
            using MultipartFormDataContent content = new MultipartFormDataContent();
            using FileStream fileStream = File.OpenRead(filePath);

            content.Add(new StreamContent(fileStream), "image", Path.GetFileName(filePath));

            HttpResponseMessage response = await _httpClient.PostAsync("api/Offers/image", content);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            ImageUploadDto? result = await response.Content.ReadFromJsonAsync<ImageUploadDto>();

            return result?.FileName;
        }
    }
}