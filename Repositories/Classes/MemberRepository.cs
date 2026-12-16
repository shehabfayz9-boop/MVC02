using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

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

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbcontext.Members.FindAsync(id, ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbcontext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            dbcontext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct)
        {
            return await dbcontext.Members.AnyAsync(exp, ct);
        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbcontext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
             return await SaveAsync(ct);
        }
    }
}
