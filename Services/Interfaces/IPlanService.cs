using MVC02.ViewModels.plan;

namespace MVC02.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> ToggleActiveStatusAsync(int id, CancellationToken ct = default);
    }
}
