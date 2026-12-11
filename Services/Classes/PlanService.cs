using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.plan;

namespace MVC02.Services.Classes
{
    public class PlanService: IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await planRepo.GetAllAsync();

            var PlanVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            
            var HasMemberships = await membershipRepo
                 .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            EditPlanViewModel PlanVM = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return PlanVM;
        }
       
        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id);

            if (planDB is null || !planDB.IsActive) return false;
            var HasMemberships = await membershipRepo
               .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
                return true;
            return false;

        }

        public async Task<bool> ToggleActiveStatusAsync(int id, CancellationToken ct = default)
        {
            //Get the plan from the database
            var plan =await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return false;
            //soft delet 
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            //save changes ()
           return await planRepo.UpdateAsync(ct) > 0 ;

        }
    }

}
