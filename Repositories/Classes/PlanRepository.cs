using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Controllers;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
namespace MVC02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbcontextc dbcontext;

        public PlanRepository(GymDbcontextc dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbcontext.Plans.ToListAsync(ct);
        }
    }
    
     

       

   
    
}

