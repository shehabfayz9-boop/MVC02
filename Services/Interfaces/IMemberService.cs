using MVC02.Entities;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    }
}
