using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private GymDbcontextc context = new GymDbcontextc();
        public IActionResult IndexTest()
        {
            return View();
        }
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
