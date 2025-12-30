using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ProductManagementSystem_UsingAPI.Services
{
    public class ProductRateService : IProductRateService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProductRateService(HttpClient httpClient, IConfiguration config, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        private string BaseUrl => _config["ApiBaseUrl"] + "ProductRate/";


        private void AddAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JWToken");
            _httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(token))
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<ProductRateDto>> GetAllAsync()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(BaseUrl);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException("Please login again.");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ProductRateDto>>() ?? new();
        }

        public async Task<ProductRateDto?> GetByIdAsync(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(BaseUrl + id);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<ProductRateDto>();
        }

        public async Task CreateAsync(ProductRateRequestDto dto)
        {
            AddAuthHeader();
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, dto);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Create failed");
        }

        public async Task UpdateAsync(int id, ProductRateRequestDto dto)
        {
            AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync(BaseUrl + id, dto);
          
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Update failed");
        }

        public async Task DeleteAsync(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync(BaseUrl + id);
            if (!response.IsSuccessStatusCode) throw new InvalidOperationException("Delete failed");
        }

      

        public async Task<List<ProductRateDto>> GetByProductIdAsync(int productId)
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(BaseUrl + $"product/{productId}");
            if (!response.IsSuccessStatusCode) return new List<ProductRateDto>();
            return await response.Content.ReadFromJsonAsync<List<ProductRateDto>>() ?? new List<ProductRateDto>();
        }
        public async Task<ProductRateDto?> GetLatestByProductIdAsync(int productId)
        {
            AddAuthHeader();

            var url = $"{BaseUrl}latest/{productId}";
            Console.WriteLine("REQUEST URL => " + url);

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ProductRateDto>();
        }



    }
}
