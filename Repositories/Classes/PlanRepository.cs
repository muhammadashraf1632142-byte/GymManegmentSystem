using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Repositories.Classes
{
    public class PlanRepository : IplanRepositories
    {
        //database conection
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Plans.AsNoTracking().ToListAsync(ct);
        }
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);

        }

        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            _context.Plans.Update(plan);
            return await _context.SaveChangesAsync(ct);
        }
     }
}
