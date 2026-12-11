using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result =await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
    }
}
