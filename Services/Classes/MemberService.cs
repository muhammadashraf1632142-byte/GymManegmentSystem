using GymProject.Repositories.Interfaces;
using GymProject.Services.Interfaces;
using GymProject.ViewModels.Member;

namespace GymProject.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IReadOnlyList<MemberListViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return members.Select(member => new MemberListViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString()
            }).ToList();
        }

        public async Task<MemberDetailsViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member == null)
            {
                return null;
            }

            var currentMembership = member.MemberSubscription
                .Where(membership => membership.EndDate > DateTime.Now)
                .OrderByDescending(membership => membership.StartDate)
                .FirstOrDefault();

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth,
                Address = $"{member.Address.BuildingNumber} {member.Address.street}, {member.Address.city}",
                CurrentMembership = currentMembership == null ? null : new MemberMembershipViewModel
                {
                    PlanName = currentMembership.Plan.Name,
                    Status = currentMembership.Status,
                    StartDate = currentMembership.StartDate,
                    EndDate = currentMembership.EndDate
                }
            };
        }
    }
}
