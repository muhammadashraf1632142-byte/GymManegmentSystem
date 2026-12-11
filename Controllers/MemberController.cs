using GymProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymProject.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            return View(await _memberService.GetAllAsync(ct));
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetByIdAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
