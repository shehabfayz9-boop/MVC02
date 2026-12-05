using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;


namespace MVC02.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository planRepo;

        public PlanController(IPlanRepository planRepo)
         {
             this.planRepo = planRepo;
         }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();
            return View(plans);
        }
    }
}
