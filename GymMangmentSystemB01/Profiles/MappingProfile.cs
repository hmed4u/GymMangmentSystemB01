using AutoMapper;
using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.ViewModels.MemberViewModela;
using GymMangmentSystemB01.ViewModels.PlanViewModels;

namespace GymMangmentSystemB01.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
                {
            MapMember();
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();            
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());

        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
        .ForMember(dest => dest.Address,
        opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
        .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.BirthDate.ToShortDateString()))
        .ForMember(dest => dest.PlanName,
        opt => opt.MapFrom(src => src.MemberSubscriptions.Select(m => m.Plan.Name).FirstOrDefault()))
        .ForMember(dest => dest.MemberShipStartDate
        , opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ?
        src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
        .ForMember(dest => dest.MemberShipStatus, opt => opt.MapFrom(src =>
        src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First() : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    City = src.City,
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber.ToString()
                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber.ToString();
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.UtcNow;
                });

        }
    }
}
