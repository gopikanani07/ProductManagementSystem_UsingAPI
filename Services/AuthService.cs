using ProductManagementSystem_UsingAPI.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProductManagementSystem_UsingAPI.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly IHttpContextAccessor _context;

        public AuthService(
            HttpClient httpClient,
            IConfiguration config,
            IHttpContextAccessor context)
        {
            _httpClient = httpClient;
            _config = config;
            _context = context;
        }

        private string BaseUrl => _config["ApiBaseUrl"] + "auth/";

        public async Task LoginAsync(LoginDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                BaseUrl + "login", dto);

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("Invalid credentials");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);

            var token = result.GetProperty("token").GetString();
            var userName = result.GetProperty("userName").GetString();
            var email = result.GetProperty("email").GetString();

            var session = _context.HttpContext!.Session;

            session.SetString("JWToken", token!);
            session.SetString("UserName", userName!);
            session.SetString("Email", email!);

            Console.WriteLine("JWT Stored: " + token);
            Console.WriteLine("UserName Stored: " + userName);
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                BaseUrl + "register", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
              

                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(error)
                        ? "Registration failed"
                        : error
                );
            }
            var response1 = await _httpClient.PostAsJsonAsync(
              BaseUrl + "login", dto);

            if (!response1.IsSuccessStatusCode)
                throw new InvalidOperationException("Invalid credentials");

            var json = await response1.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);

            var token = result.GetProperty("token").GetString();
            var userName = result.GetProperty("userName").GetString();
            var email = result.GetProperty("email").GetString();

            var session = _context.HttpContext!.Session;

            session.SetString("JWToken", token!);
            session.SetString("UserName", userName!);
            session.SetString("Email", email!);
        }


        public void Logout()
        {
            var session = _context.HttpContext!.Session;

            session.Remove("JWToken");
            session.Remove("UserName");
            session.Remove("Email");
        }

        public bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(
                _context.HttpContext!.Session.GetString("JWToken"));
        }

        public string? GetUserName()
        {
            return _context.HttpContext!.Session.GetString("UserName");
        }

        public string? GetEmail()
        {
            return _context.HttpContext!.Session.GetString("Email");
        }
    }
}
