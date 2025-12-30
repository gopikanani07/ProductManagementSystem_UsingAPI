using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;
using System.Text.Json;

namespace ProductManagementSystem_UsingAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ProductService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        private string BaseUrl => _config["ApiBaseUrl"] + "Product/";

        public async Task<List<ProductDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ProductDto>>(BaseUrl);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ProductDto>(BaseUrl + id);
        }

        public async Task<ProductDto> CreateAsync(ProductDto Product)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, Product);
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
        public async Task<ProductDto> UpdateAsync(int id, ProductDto product)
        {
            // Ensure ProductId is correct
            product.ProductId = id;

            var response = await _httpClient.PutAsJsonAsync(BaseUrl + id, product);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Error: {response.StatusCode} - {error}");
            }

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }




        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync(BaseUrl + id);

            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var error = JsonSerializer.Deserialize<ErrorResponseDto>(
                    content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

               
                if (error?.Errors != null && error.Errors.Any())
                    throw new InvalidOperationException(error.Errors.First());

                throw new InvalidOperationException("Delete failed.");
            }
        }

        public async Task<int> GetCountAsync()
        {
            var response = await _httpClient.GetAsync(BaseUrl);

            if (!response.IsSuccessStatusCode)
                return 0;

            var parties = await response.Content.ReadFromJsonAsync<List<ProductDto>>();

            return parties?.Count ?? 0;
        }




    }

}
