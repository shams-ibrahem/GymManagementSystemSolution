using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository:IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> FirstOtDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetALLAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.Membership.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }
    }
}
