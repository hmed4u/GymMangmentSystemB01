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

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

            if (!IsOld)
                return false;

            var emilExists = await _memberRepository.AnyAsync(m => m.Email == model.Email, cancellationToken);
            var phoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone, cancellationToken);

            if (emilExists || phoneExists)
                return false;

            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            return  await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdatedAsync(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, cancellationToken : cancellationToken);
            if(member is not null)
            {
                return _mapper.Map<Member, UpdateMemberViewModel>(member);
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default)
        {
            var EmailExists = await _memberRepository.AnyAsync(m=>m.Email == model.Email && m.Id != id, cancellationToken);
            if (EmailExists)
                return false;

            var PhoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, cancellationToken);
            if (PhoneExists)
                return false;

            var member = await _memberRepository.FirstOrDefaultAsync(x => x.Id == id,true, cancellationToken: cancellationToken);
            if (member is null)
                return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;

            return await _memberRepository.UpdeteAsync(cancellationToken) > 0;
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
