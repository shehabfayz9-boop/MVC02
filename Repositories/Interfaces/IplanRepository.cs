using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface IPlanRepository
    {

        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
    }
}
