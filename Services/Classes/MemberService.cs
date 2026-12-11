using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }

       

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await memberRepo.GetAllsAsync(ct);
            var memberVM = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.phoneNumber,
                Gender = m.Gender.ToString()
            });
            return memberVM;
        }
    }
}
