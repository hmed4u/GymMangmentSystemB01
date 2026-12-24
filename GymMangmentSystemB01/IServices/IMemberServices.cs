using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.ViewModels.MemberViewModela;

namespace GymMangmentSystemB01.IServices
{
    public interface IMemberServices
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default);

        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int Id, CancellationToken cancellationToken = default);

        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default);

        public Task<UpdateMemberViewModel?> GetMemberToUpdatedAsync(int id, CancellationToken cancellationToken = default);
        public Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default);
    }
}
