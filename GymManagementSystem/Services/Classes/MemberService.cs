using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;

namespace GymManagementSystem.Services.Classes
{
    public class MemberService:IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetALLAsync(ct);

            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return viewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);

            if (member is null) return null;
             
            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.Membership.FirstOrDefault();

            if(membership is not null)
                viewModel.MembershipStatus = membership.Status;

            return viewModel;
        }
    }
}
