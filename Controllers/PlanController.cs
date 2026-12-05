using GymProject.Context;
using GymProject.Repositories.Classes;
using GymProject.Repositories.Interfaces;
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
            return View(plans);
        }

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

            return View(plan);
        }
    }
}
