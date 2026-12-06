using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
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
        }
    }
}
