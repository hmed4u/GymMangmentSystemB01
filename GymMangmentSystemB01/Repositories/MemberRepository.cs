using GymMangmentSystemB01.Contexts;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq.Expressions;

namespace GymMangmentSystemB01.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
                {
            this._dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken cancellationToken = default)
        {
           return await _dbContext.Members.AnyAsync(expression, cancellationToken);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression,bool tracking, CancellationToken cancellationToken = default)
        {
            IQueryable<Member> query = _dbContext.Members;
            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(expression, cancellationToken);
        }

        public async Task<int> UpdeteAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        async Task<int> IMemberRepository.AddAsync(Member member, CancellationToken cancellationToken)
        {
            _dbContext.Members.Add(member);
            
            try
            {
               return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch(DbUpdateException ex) 
            {
                Console.WriteLine(ex);
                return 0;
            }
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
