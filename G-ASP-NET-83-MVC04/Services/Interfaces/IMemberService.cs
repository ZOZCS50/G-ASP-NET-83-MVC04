using GymManagement.ViewModels.Members;

namespace G_ASP_NET_83_MVC04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
    }
}
