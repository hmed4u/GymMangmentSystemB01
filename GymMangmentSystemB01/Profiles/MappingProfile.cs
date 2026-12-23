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
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();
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
            
            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());




        }

    }
}
