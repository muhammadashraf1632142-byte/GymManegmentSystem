using GymProject.Context;
using GymProject.Entites;
using GymProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymProject.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _context;
        public MembershipRepository(GymDbContext context)
        {
            this._context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<Memberships, bool>> expression, CancellationToken ct = default)
        {
            return await _context.Memberships.AnyAsync(expression, ct);
        }
    }
}
