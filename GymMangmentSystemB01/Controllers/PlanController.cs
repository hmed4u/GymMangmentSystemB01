using GymMangmentSystemB01.Entities;
using GymMangmentSystemB01.IRepositories;
using GymMangmentSystemB01.IServices;
using GymMangmentSystemB01.Repositories;
using GymMangmentSystemB01.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
namespace GymMangmentSystemB01.Controllers
{
    public class PlanController : Controller
    {
        
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            this._planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var planViewModels = await _planService.GetAllAsync(cancellationToken);
            return View(planViewModels);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
        {
           
         var UpdatedPlan = await _planService.GetToUpdateAsync(id, cancellationToken);

            if (UpdatedPlan is null) 
            {
                TempData["ErrorMessage"] = "Plan Not Found or Cannot be Updated";
                return RedirectToAction(nameof(Index));
            }

            return View(UpdatedPlan);
        }

       [ValidateAntiForgeryToken] 
       [HttpPost]
       public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken = default) 
       {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ErrorCount : " + ModelState.ErrorCount);
                return View(updatedPlan);
            }

            var result = await _planService.UpdateAsync(id, updatedPlan, cancellationToken);
           
            if (result)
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


        public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken = default)
        {
            var result = await _planService.ToggleActivationAsync(id, cancellationToken);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Toggled Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Failed To Updated";
            }
            return RedirectToAction(nameof(Index));
                
        }
    }
}
