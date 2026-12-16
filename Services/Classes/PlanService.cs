using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels;
using GymProject.ViewModels.Plan;

namespace GymProject.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IplanRepositories _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IplanRepositories planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IReadOnlyList<PlanViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return plans.Select(plan => new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            }).ToList();
        }

        public async Task<EditPlanViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive || await HasMembershipAsync(id, ct))
            {
                return null;
            }

            return new EditPlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> UpdateAsync(int id, EditPlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive || await HasMembershipAsync(id, ct))
            {
                return false;
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null || await HasMembershipAsync(id, ct))
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(plan, ct) > 0;
        }

        private Task<bool> HasMembershipAsync(int planId, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(membership => membership.PlanId == planId && membership.EndDate > DateTime.Now, ct);
        }
    }
}
