using GymMangmentSystemB01.Entities;

namespace GymMangmentSystemB01.IRepositories
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
