using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Memberships;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
            MapTrainer();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Membership.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.Membership.Any() ? s.Membership.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.Membership.Any() ? s.Membership.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address(){
                    BuildNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src,dest) =>
                {
                    dest.Address.BuildNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });


        }

        private void MapMemberships()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address,opt => opt.MapFrom(src => src.Address.BuildNumber + " - " + src.Address.Street + " - " + src.Address.City))
                .ForMember(dest => dest.DateOfBirth,opt => opt.MapFrom(src => src.DateOfBirth))
                .ForMember(dest => dest.HireDate,opt => opt.MapFrom(src => src.HireDate));
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("d")))
                .ForMember(d => d.HireDate, o => o.MapFrom(s => s.HireDate.ToShortDateString()));
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address { BuildNumber = s.BuildingNumber, City = s.City, Street = s.Street }));
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildNumber))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street));
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(d => d.Name, o => o.Ignore())
                .AfterMap((s, d) => { d.Address.BuildNumber = s.BuildingNumber; d.Address.City = s.City; d.Address.Street = s.Street; });

        }
    }
}
