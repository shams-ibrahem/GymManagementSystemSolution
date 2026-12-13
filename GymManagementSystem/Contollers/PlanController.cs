using AutoMapper;
using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System.Numerics;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planService.GetAllPlansAsync();

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited. ";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UpdatedPlan);

            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Plan Failed To Update.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully. ";
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivattionAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrprMessage"] = "Failed To Change Plan Status";

            return RedirectToAction(nameof(Index));
        }
     
    }
}