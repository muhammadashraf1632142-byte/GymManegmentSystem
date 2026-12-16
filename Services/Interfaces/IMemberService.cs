using GymProject.ViewModels.Member;

namespace GymProject.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IReadOnlyList<MemberListViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
