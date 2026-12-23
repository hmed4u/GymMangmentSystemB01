using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.ViewModels.MemberViewModela;

namespace GymMangmentSystemB01.IServices
{
    public interface IMemberServices
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int Id, CancellationToken cancellationToken = default);
    }
}
