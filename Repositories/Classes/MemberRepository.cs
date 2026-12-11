using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;

namespace MVC02.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbcontextc dbcontext;

        public MemberRepository(GymDbcontextc dbcontext)
        {
            this.dbcontext = dbcontext;
        }


        public async Task<IEnumerable<Member>> GetAllsAsync(CancellationToken ct = default)
        {
            return await dbcontext.Members.AsNoTracking().ToListAsync(ct);
        }
    }
}
