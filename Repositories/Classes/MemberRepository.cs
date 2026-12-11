using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymProject.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;

        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Members
                .AsNoTracking()
                .Include(member => member.MemberSubscription)
                .ThenInclude(membership => membership.Plan)
                .SingleOrDefaultAsync(member => member.Id == id, ct);
        }
    }
}
