using GymProject.Entites;

namespace GymProject.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
