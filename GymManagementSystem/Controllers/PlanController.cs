using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index()
        {
            var Plans =  await _planRepository.GetAllAsync();
            return View(Plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        { 
            var plan = await _planRepository.GetPlanByIdAsync(id);

            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited. ";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if(hasCurrentMembershipsAsync)
            {
                TempData["ErrorMessage"] = "This Plan has Memberships. ";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        public async Task<IActionResult> Edit([FromRoute] int id,Plan UpdatedPlan, CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(UpdatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited. ";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMembershipsAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasCurrentMembershipsAsync)
            {
                TempData["ErrorMessage"] = "This Plan has Memberships. ";
                return RedirectToAction(nameof(Index));
            }

            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.Description = UpdatedPlan.Description;

            var result = await _planRepository.UpdateAsync(ct);

            if(result == 0)
            {
                TempData["ErrorMessage"] = "Plan Failed To Update.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully. ";
            return RedirectToAction(nameof(Index));

        }
    }
}
