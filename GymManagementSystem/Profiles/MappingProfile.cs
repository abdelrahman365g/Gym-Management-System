using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Memberships;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapMember();
        MapTrainer();
        MapMembership();
        MapSession();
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

        CreateMap<CreateMemberViewModel, Member>().ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
        {
            BuildingNumber = src.BuildingNumber,
            Street = src.Street,
            City = src.City
        }));

        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.PhotoUrl, opt => opt.MapFrom(src => src.Photo));

        CreateMap<UpdateMemberViewModel, Member>().ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
                dest.Address.City = src.City;
                dest.UpdatedAt = DateTime.Now;
            });
    }

    private void MapTrainer()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));


        CreateMap<Trainer, TrainerDetailsViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Speciality.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }))
            .AfterMap((src, dest) => { dest.HireDate = DateTime.Now; });

        CreateMap<Trainer, UpdateTrainerViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Speciality));

        CreateMap<UpdateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
                dest.Address.City = src.City;
                dest.Speciality = src.Specialties;
                dest.UpdatedAt = DateTime.Now;
            });
    }

    private void MapMembership()
    {
        CreateMap<Membership, MembershipViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

        CreateMap<Member, MemberSelectListViewModel>();
        CreateMap<Plan, PlanSelectListViewModel>();
    }

    private void MapSession()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

        CreateMap<CreateSessionViewModel, Session>();
        CreateMap<UpdateSessionViewModel, Session>();
        CreateMap<Session, UpdateSessionViewModel>();
        CreateMap<Trainer, TrainerSelectListViewModel>();
    }
}