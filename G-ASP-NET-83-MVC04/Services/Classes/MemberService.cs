using G_ASP_NET_83_MVC04.Repositories.Interfaces;
using G_ASP_NET_83_MVC04.Services.Interfaces;
using GymManagement.ViewModels.Members;
using GymManagementSystemG02.Entities;

namespace G_ASP_NET_83_MVC04.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;

            var member = new Member()
            {
                Name=createMember.Name,
                Email=createMember.Email,
                Phone=createMember.Phone,
                DateOfBirth=createMember.DateOfBirth,
                Gender=createMember.Gender,
                Address=new Address() {BuildingNumber=createMember.BuildingNumber,Street=createMember.Street,City=createMember.City }
            };

            return await _memberRepository.AddAsync(member,ct)>0;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);

            var membersViewModel = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString()
            });

            return membersViewModel;


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            
            if (member is null) return null;

            var memberViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth=member.DateOfBirth.ToString(),
                Address=$"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"

            };

            return memberViewModel;
        }
    }
}
