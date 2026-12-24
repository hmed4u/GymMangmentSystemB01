using GymMangmentSystemB01.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystemB01.IRepositories
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken cancellationToken = default);
        public Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime now,CancellationToken cancellationToken = default);
        public Task<int> AddAsync(Member member, CancellationToken cancellationToken = default);
        public Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken cancellationToken = default);
        public Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression,bool tracking = false, CancellationToken cancellationToken = default);
        public Task<int> UpdeteAsync(CancellationToken cancellationToken = default);
    }
}
