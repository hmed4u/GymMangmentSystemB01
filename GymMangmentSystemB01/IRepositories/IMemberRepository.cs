using GymMangmentSystemB01.Entities;

namespace GymMangmentSystemB01.IRepositories
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken cancellationToken = default);
        public Task<Member?> GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(int id,DateTime now,CancellationToken cancellationToken = default);
    }
}
