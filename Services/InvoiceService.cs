using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;
using System.Net.Http;

namespace ProductManagementSystem_UsingAPI.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _context;

        public InvoiceService(HttpClient http, IConfiguration config, IHttpContextAccessor context)
        {
            _http = http;
            _config = config;
            _context = context;
        }

        private string BaseUrl => _config["ApiBaseUrl"] + "Invoice/";

        private void AddAuth()
        {
            var token = _context.HttpContext?.Session.GetString("JWToken");
            _http.DefaultRequestHeaders.Authorization = null;
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<InvoiceDto>> GetAllAsync()
        {
            AddAuth();
            return await _http.GetFromJsonAsync<List<InvoiceDto>>(BaseUrl + "all") ?? new();
        }

        public async Task CreateAsync(InvoiceRequestDto dto)
        {
            AddAuth();
            await _http.PostAsJsonAsync(BaseUrl, dto);
        }

        public async Task UpdateAsync(int id, InvoiceRequestDto dto)
        {
            AddAuth();
            await _http.PutAsJsonAsync(BaseUrl + id, dto);
        }

        public async Task DeleteAsync(int id)
        {
            AddAuth();
            await _http.DeleteAsync(BaseUrl + id);
        }
        public async Task<List<InvoiceDto>> GetInvoicesByPartyAsync(int partyId)
        {
            AddAuth();
            var response = await _http.GetAsync($"{BaseUrl}?partyId={partyId}");
            response.EnsureSuccessStatusCode();

            var invoices = await response.Content.ReadFromJsonAsync<List<InvoiceDto>>();
            return invoices ?? new List<InvoiceDto>();
        }
    }

}
