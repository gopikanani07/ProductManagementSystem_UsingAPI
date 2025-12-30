using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Controllers
{
    public class ProductRateController : Controller
    {
        private readonly IProductRateService _service;
        private readonly IProductService _productService;

        public ProductRateController(IProductRateService service, IProductService productService)
        {
            _service = service;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _service.GetAllAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _productService.GetAllAsync();
            return View(new ProductRateRequestDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductRateRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _productService.GetAllAsync();
                return View(dto);
            }

            await _service.CreateAsync(dto);
            TempData["Success"] = "Product rate added successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var pr = await _service.GetByIdAsync(id);
            if (pr == null) return NotFound();

            ViewBag.Products = await _productService.GetAllAsync();
            var dto = new ProductRateRequestDto
            {
                ProductId = pr.ProductId,
                Rate = pr.Rate,
                EffectiveDate = pr.EffectiveDate
            };
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, ProductRateRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _productService.GetAllAsync();
                return View(dto);
            }

            await _service.UpdateAsync(id, dto);
            TempData["Success"] = "Product rate updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Product rate deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> LatestRate(int productId)
        {

            var rate = await _service.GetLatestByProductIdAsync(productId);
            if (rate == null) return NotFound();

            return View(rate);
        }

        public async Task<IActionResult> ProductRates(int productId)
        {
            var product = await _productService.GetByIdAsync(productId);
            if (product == null)
                return NotFound();

            var rates = await _service.GetByProductIdAsync(productId);

            var vm = new ProductRatesViewModel
            {
                ProductId = productId,
                ProductName = product.ProductName,
                Rates = rates
            };

            return View(vm);
        }

    }
}
