using GymManagement.ViewModels.Members;
using GymManagementSystemG02.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC04.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetByIdAsync(int id ,CancellationToken ct = default);

        Task<int> AddAsync(Member entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
    }
}
