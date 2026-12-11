using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.plan;


namespace MVC02.Controllers
{
    public class PlanController : Controller
    {

        
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansVM = await planService.GetAllPlansAsync(ct);
            return View(plansVM);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {


            var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM == null)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);

        }
           
        
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            return View(plan);

            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {


                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(plan);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planService.ToggleActiveStatusAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update the plan status. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
