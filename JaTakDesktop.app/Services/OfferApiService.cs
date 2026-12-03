using System.Net.Http;
using System.Net.Http.Json;
using JaTak.WebApi.DTOs;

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
        public async Task<bool> CreateOfferAsync(CreateOfferDto offer)
        {
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/Offers", offer);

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