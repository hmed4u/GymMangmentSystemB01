using GymMangmentSystemB01.Entities;
using System.Linq.Expressions;

namespace GymMangmentSystemB01.IRepositories
{
    public interface IMemberShipRepository
    {
        public Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default);

    }
}
