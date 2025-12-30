using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Models;
using ProductManagementSystem_UsingAPI.Services;

namespace ProductManagementSystem_UsingAPI.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // LOGIN - GET
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _authService.LoginAsync(model);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // REGISTER - GET
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER - POST
        [HttpPost]
       
   
        public async Task<IActionResult> Register(RegisterDto model)
        {
           

            try
            {
                await _authService.RegisterAsync(model);
                TempData["Success"] = "Registration successful. Please login.";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }


        // LOGOUT
        public IActionResult Logout()
        {
            _authService.Logout();
            return RedirectToAction(nameof(Login));
        }
    }

}
