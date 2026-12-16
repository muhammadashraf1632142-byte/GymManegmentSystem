using GymProject.Entites;

namespace GymProject.Repositories.Interfaces
{
    public interface IplanRepositories
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);
    }
} 
