using GymMangmentSystemB01.Contexts;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemB01.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext _dbContext)
        {
                    this._dbContext = _dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync();
            return plans;
        } 
    }
}
