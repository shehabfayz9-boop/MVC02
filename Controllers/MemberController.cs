using GymManagement.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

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


        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var result =await memberService.GetMemberDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction("Index");
            }
            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newMember);

            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
               ModelState.AddModelError(string.Empty, "Failed to create member.");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member created successfully.";

            return RedirectToAction(nameof(Index));

           
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updatedMember);
            var result = await memberService.UpdateMemberAsync(id, updatedMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member.");
                return View(updatedMember);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
