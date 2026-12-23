using AutoMapper;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using GymMangmentSystemB01.IServices;
using GymMangmentSystemB01.ViewModels.MemberViewModela;

namespace GymMangmentSystemB01.Services
{
    public class MemberService : IMemberServices
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
                {
            this._memberRepository = memberRepository;
            this._mapper = mapper;
        }

        async Task<IEnumerable<MemberViewModel>> IMemberServices.GetAllMembersAsync(CancellationToken cancellationToken)
        {
            var members = await  _memberRepository.GetAllMembersAsync(cancellationToken);

            var meberViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return meberViewModels;
        }

        async Task<MemberDetailsViewModel?> IMemberServices.GetMemberDetailsAsync(int Id, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMemberShipAsync(Id, now, cancellationToken);
            if (member == null) 
                return null;

            var memberDetails = _mapper.Map<Member, MemberDetailsViewModel>(member);
            return memberDetails;
        }
    }
}
