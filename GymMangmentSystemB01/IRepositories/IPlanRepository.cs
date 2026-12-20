using GymMangmentSystemB01.Entities;

namespace GymMangmentSystemB01.IRepositories
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task<Plan?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        public Task<int> UpdateAsync(CancellationToken cancellationToken = default);
    }
}
