using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;
using ProductManagementSystem_UsingAPI.Services;

namespace ProductManagementSystem_UsingAPI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IProductRateService _productRateService;

        public ProductController(IProductService productService, IProductRateService productRateService)
        {
            _productService = productService;
            _productRateService = productRateService;
        }

        // INDEX - LIST PRODUCTS
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();

            foreach (var product in products)
            {
                if (product.ProductId.HasValue)
                {
                    var latestRateDto = await _productRateService.GetLatestByProductIdAsync(product.ProductId.Value);
                    product.LatestRate = latestRateDto?.Rate ?? 0;
                }
                else
                {
                    product.LatestRate = 0;
                }
            }


            return View(products);
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _productService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // EDIT - GET
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDto model)
        {
            if (id != model.ProductId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _productService.UpdateAsync(id, model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }



        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productService.DeleteAsync(id);
                TempData["Success"] = "Product deleted successfully.";
            }
            catch (Exception ex)
            {
                // Capture FK error from API
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
