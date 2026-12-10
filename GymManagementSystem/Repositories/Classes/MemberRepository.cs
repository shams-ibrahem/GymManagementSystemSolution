using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository:GenaricRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.Membership.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
           return _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
