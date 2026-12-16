<<<<<<< HEAD
using GymProject.ViewModels.Member;
=======
﻿using GymProject.ViewModels.Member;
>>>>>>> friend/Gym05

namespace GymProject.Services.Interfaces
{
    public interface IMemberService
    {
<<<<<<< HEAD
        Task<IReadOnlyList<MemberListViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
=======
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);

        Task<UpdateViewModel> GetMemberToUpdateAsync(int id , CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id ,UpdateViewModel updateModel, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
>>>>>>> friend/Gym05
    }
}
