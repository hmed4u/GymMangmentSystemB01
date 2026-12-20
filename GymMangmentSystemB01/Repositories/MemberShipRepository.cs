using GymMangmentSystemB01.Contexts;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangmentSystemB01.Repositories
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext)
        {
                    _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbContext.MemberShips.AnyAsync(predicate, cancellationToken);
        }
    }
}
