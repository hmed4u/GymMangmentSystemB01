using GymMangmentSystemB01.IServices;
using GymMangmentSystemB01.ViewModels.MemberViewModela;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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
        [HttpGet]
        public  IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel Model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(Model);

            var result =await _memberServices.CreateMemberAsync(Model, cancellationToken);

            if (result)
            {
                TempData["SuccessMessage"] = "Member Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone Or DateOfBirth Invalid ");
                return View(Model);
            }


        }
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken cancellationToken)
        {
            var member = await _memberServices.GetMemberToUpdatedAsync(id, cancellationToken);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit( int id, UpdateMemberViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberServices.UpdateMemberAsync(id, model, cancellationToken);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Updted";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Member");
                return View(model);
            }
        }
    }
}
