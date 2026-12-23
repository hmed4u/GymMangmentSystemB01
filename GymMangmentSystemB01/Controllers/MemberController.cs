using GymMangmentSystemB01.IServices;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystemB01.Controllers
{
    public class MemberController : Controller 
    {
        private readonly IMemberServices _memberServices;

        public MemberController(IMemberServices memberServices)
                {
            this._memberServices = memberServices;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var members = await _memberServices.GetAllMembersAsync(cancellationToken);

            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var member = await _memberServices.GetMemberDetailsAsync(id, cancellationToken);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
