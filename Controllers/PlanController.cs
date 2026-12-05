using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
using GymProject.ViewModels;
using GymProject.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanRepositories planRepo;
        private readonly IMembershipRepository membershipRepo;
        public PlanController(IplanRepositories planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).ToList();
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return NotFound();
            }

            var hasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                ModelState.AddModelError(string.Empty, "Cannot edit this plan because it has active memberships.");
                return View(plan);
            }
            // Map the plan entity to the plan view model
            EditPlanViewModel planViewModel = new EditPlanViewModel
            {
                 Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
             };
            return View(planViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
           

           var plandb = await planRepo.GetByIdAsync(id);
            if (plandb == null || !plandb.IsActive)
            {
             return RedirectToAction(nameof(Index));
            }
            var hasMembership = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                ModelState.AddModelError(string.Empty, "Cannot edit this plan because it has active memberships.");
                return View(plan);
            }
            plandb.Price = plan.Price;
            plandb.DurationDays = plan.DurationDays;
            plandb.Description= plan.Description;
            plandb.UpdatedAt = DateTime.Now;
            var result = await planRepo.UpdateAsync(plandb, ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan.");
                return View(plan);
            }
         }
    }
}
