using Microsoft.AspNetCore.Mvc;
using ProductManagementSystem_UsingAPI.Interfaces;
using ProductManagementSystem_UsingAPI.Models;

namespace ProductManagementSystem_UsingAPI.Controllers
{
    public class PartyController : Controller
    {
        private readonly IPartyService _partyService;

        public PartyController(IPartyService partyService)
        {
            _partyService = partyService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _partyService.GetAllAsync());
        }

        public IActionResult Create()
        {
            return View(new PartyDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _partyService.CreateAsync(model);
            TempData["Success"] = "Party added successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var party = await _partyService.GetByIdAsync(id);
            if (party == null) return NotFound();
            return View(party);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PartyDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _partyService.UpdateAsync(id, model);
            TempData["Success"] = "Party updated successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _partyService.DeleteAsync(id);
                TempData["Success"] = "Party deleted successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "This party cannot be deleted because it is used in other records.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
