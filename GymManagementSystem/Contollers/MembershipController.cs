using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Contollers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Membership Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this Membership");
                await PopulateDropDownAsync(ct);
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = "Can not Cncel this membership.";

            return RedirectToAction(nameof(Index));
        }
    }
}
