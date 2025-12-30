using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using System.Net.Http;
using System.Net.Http.Headers;

public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly IPartyService _partyService;

    public HomeController(
        IProductService productService,
        IPartyService partyService)
    {
        _productService = productService;
        _partyService = partyService;
    }
  
    public async Task<IActionResult> Index()
    {
        var productCount = await _productService.GetCountAsync();
        var partyCount = await _partyService.GetCountAsync();

        ViewBag.ProductCount = productCount;
        ViewBag.PartyCount = partyCount;

        return View();
    }
}
