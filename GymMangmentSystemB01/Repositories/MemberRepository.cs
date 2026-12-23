using GymMangmentSystemB01.Contexts;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemB01.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
                {
            this._dbContext = dbContext;
        }
        async Task<IEnumerable<Member>> IMemberRepository.GetAllMembersAsync(CancellationToken cancellationToken)
        {
           return await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken);
        }

        async Task<Member?> IMemberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id, DateTime now, CancellationToken cancellationToken)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }
    }
}
