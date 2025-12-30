using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPartyService _partyService;
        private readonly IProductService _productService;
        private readonly IProductRateService _rateService;

        public InvoiceController(
            IInvoiceService invoiceService,
            IPartyService partyService,
            IProductService productService,
            IProductRateService rateService)
        {
            _invoiceService = invoiceService;
            _partyService = partyService;
            _productService = productService;
            _rateService = rateService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _invoiceService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Parties = await _partyService.GetAllAsync();
            ViewBag.Products = await _productService.GetAllAsync();
            return View(new InvoiceRequestDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(InvoiceRequestDto dto)
        {
            await _invoiceService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _invoiceService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> ByParty(int partyId)
        {
            var invoices = await _invoiceService.GetInvoicesByPartyAsync(partyId);
            ViewBag.PartyName = invoices[0].PartyName;
            return View(invoices);
        }
    }

}
