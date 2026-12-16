using GymProject.ViewModels;
using GymProject.ViewModels.Plan;

namespace GymProject.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IReadOnlyList<PlanViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, EditPlanViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
