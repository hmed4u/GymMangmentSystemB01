using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using GymMangmentSystemB01.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
namespace GymMangmentSystemB01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanController(IPlanRepository _planRepository, IMemberShipRepository memberShipRepository)
        {
            this._planRepository = _planRepository;
            this._memberShipRepository = memberShipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Not Found Or Is InActive";
                return RedirectToAction(nameof(Index));
            }

            var memberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
        
            if(memberShip)
            {
                TempData["ErrorMessage"] = "Plan Has Active MemberShip";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }
        [HttpPost]
       public async Task<IActionResult> Edit(int id, Plan updatedPlan, CancellationToken cancellationToken = default) 
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ErrorCount : " + ModelState.ErrorCount);
                return View(updatedPlan);
            }

            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan Not Found Or Is InActive";
                return RedirectToAction(nameof(Index));
            }

            var memberShip = await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);

            if (memberShip)
            {
                TempData["ErrorMessage"] = "Plan Has Active MemberShip";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(cancellationToken);

            if(result > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Db Update Error"); 
                return View(updatedPlan);
            }
        }

    }
}
