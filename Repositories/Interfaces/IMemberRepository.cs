using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllsAsync(CancellationToken ct=default);
    }
}
