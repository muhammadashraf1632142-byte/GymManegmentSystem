<<<<<<< HEAD
namespace GymProject.ViewModels.Member
{
    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public string Address { get; set; } = default!;
        public MemberMembershipViewModel? CurrentMembership { get; set; }
    }

    public class MemberMembershipViewModel
    {
        public string PlanName { get; set; } = default!;
        public string Status { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
=======
﻿namespace GymProject.ViewModels.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string? PlanName  { get; set; }

        public string? MembershipStatus { get; set; }

        public string? MembershipStartDate { get; set; }

        public string? MembershipEndDate { get; set; }
>>>>>>> friend/Gym05
    }
}
