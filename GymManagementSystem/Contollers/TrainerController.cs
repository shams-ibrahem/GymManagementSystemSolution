using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Contollers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService) => _trainerService = trainerService;

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _trainerService.GetAllTrainersAsync(ct));

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null) { TempData["ErrorMessage"] = "Trainer not found."; return RedirectToAction(nameof(Index)); }
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create() => View(new CreateTrainerViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            if (!await _trainerService.CreateTrainerAsync(model, ct))
            {
                ModelState.AddModelError(string.Empty, "Trainer could not be created. Check age, hire date, email and phone uniqueness.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (model is null) { TempData["ErrorMessage"] = "Trainer not found."; return RedirectToAction(nameof(Index)); }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            if (!await _trainerService.UpdateTrainerAsync(id, model, ct))
            {
                ModelState.AddModelError(string.Empty, "Trainer could not be updated. Email or phone may already be used.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (model is null) { 
                TempData["ErrorMessage"] = "Trainer not found."; 
                return RedirectToAction(nameof(Index)); 
            }
            return View(model);
        }

        [HttpPost] 
        [ActionName("DeleteConfirmed")] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id, CancellationToken ct)
        {
            if (!await _trainerService.RemoveTrainerAsync(id, ct))
                TempData["ErrorMessage"] = "Trainer cannot be deleted while sessions are assigned to them, or the trainer was not found.";
            else
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
