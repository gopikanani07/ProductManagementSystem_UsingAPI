namespace ProductManagementSystem_UsingAPI.Services
{
    using ProductManagementSystem_UsingAPI.Interfaces;
    using ProductManagementSystem_UsingAPI.Models;
    using System.IO;
    using System.Net.Http.Headers;

    public class PartyService : IPartyService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _config;

        public PartyService(
            HttpClient httpClient,
            IConfiguration config,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _config = config;
            _httpContextAccessor = httpContextAccessor;
        }

        private string BaseUrl => _config["ApiBaseUrl"] + "Party/";

        private void AddAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?
                            .Session.GetString("JWToken");

            Console.WriteLine("TOKEN FROM SESSION: " + token);

            _httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }



        public async Task<List<PartyDto>> GetAllAsync()
        {
            AddAuthHeader();

            var response = await _httpClient.GetAsync(BaseUrl);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException("Please login again.");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<PartyDto>>() ?? new();
        }



        public async Task<PartyDto?> GetByIdAsync(int id)
        {
            AddAuthHeader();
            return await _httpClient.GetFromJsonAsync<PartyDto>(BaseUrl + id);
        }

        public async Task CreateAsync(PartyDto dto)
        {
            AddAuthHeader();
            await _httpClient.PostAsJsonAsync(BaseUrl, dto);
        }

        public async Task UpdateAsync(int id, PartyDto dto)
        {
            AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync(BaseUrl + id, dto);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("Update failed");
        }

        public async Task DeleteAsync(int id)
        {
            AddAuthHeader();
            var response = await _httpClient.DeleteAsync(BaseUrl + id);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(
                    "This party cannot be deleted because it is used in other records.");
        }
        public async Task<int> GetCountAsync()
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync(BaseUrl);

            if (!response.IsSuccessStatusCode)
                return 0;

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("API JSON: " + json); // <-- check what the API actually returns

            var parties = await response.Content.ReadFromJsonAsync<List<PartyDto>>();
            return parties?.Count ?? 0;
        }


    }

}
