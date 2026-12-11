using GymProject.Services.Interfaces;
using GymProject.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymProject.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            return View(await _planService.GetAllAsync(ct));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planService.GetForEditAsync(id, ct);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited because it is missing, inactive, or has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            if (!await _planService.UpdateAsync(id, plan, ct))
            {
                ModelState.AddModelError(string.Empty, "This plan cannot be updated because it is missing, inactive, has active memberships, or the save failed.");
                return View(plan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            if (await _planService.ToggleActivationAsync(id, ct))
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "This plan could not be activated or deactivated because it is missing, has an active membership, or the save failed.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
