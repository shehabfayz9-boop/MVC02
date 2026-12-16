using AutoMapper;
using GymManagement.ViewModels.Members;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper; 

        public MemberService(IMemberRepository memberRepo , IMapper mapper)
        {

            this.memberRepo = memberRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        { 
            var members =await memberRepo.GetAllsAsync(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberVM;
        }
        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member == null) return null;
            var memberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{member.Address.BuildingNumber} {member.Address.street} {member.Address.Country}",
               
            };

            return memberVM;


        }
        public async Task<bool> AddAsync(CreateMemberViewModel creatMember, CancellationToken ct = default)
        {
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == creatMember.Email , ct))
            return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == creatMember.Phone, ct)) 
            return false;

           var member = mapper.Map<Member>(creatMember);

            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member == null) return null;

            var MemVM= mapper.Map<UpdateMemberViewModel>(member);
            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member =  await memberRepo.GetFirstOrDefault(M => M.Id == id, ct:ct);
            if (member == null) return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == updateMember.Email && M.Id != id, ct))
                return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == updateMember.Phone && M.Id != id, ct))
                return false;

            mapper.Map(updateMember, member);
             return await memberRepo.UpdateAsync(ct) >0 ;
        }
    }
}
