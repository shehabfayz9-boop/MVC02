using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbcontextc dbcontext;

        public MembershipRepository(GymDbcontextc dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> expression, CancellationToken ct = default)
        {
            return await dbcontext.Memberships.AnyAsync(expression, ct);
        }
    }
        
    
}
