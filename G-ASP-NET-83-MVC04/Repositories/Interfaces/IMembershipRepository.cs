using GymManagementSystemG02.Entities;
using System.Linq.Expressions;

namespace G_ASP_NET_83_MVC03.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
