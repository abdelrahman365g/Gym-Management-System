using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapMember();
        MapTrainer();
    }

    private void MapMember()
    {
        CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        CreateMap<Member, MemberDetailsViewModel>().ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
            .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Memberships.Select(m => m.Plan.Name).FirstOrDefault()))
            .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src =>
                    src.Memberships.Select(m => (string?)m.StartDate.ToShortDateString()).FirstOrDefault()))
            .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src =>
                    src.Memberships.Select(m => (string?)m.EndDate.ToShortDateString()).FirstOrDefault()))
            .ForMember(dest => dest.MembershipStatus,
                opt => opt.Ignore());
    }

    private void MapTrainer()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

        CreateMap<Trainer, TrainerDetailsViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));
    }
}