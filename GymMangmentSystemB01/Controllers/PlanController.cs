using GymMangmentSystemB01.IRepositories;
using GymMangmentSystemB01.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace GymMangmentSystemB01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository _planRepository)
        {
            this._planRepository = _planRepository;
        }
                
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default) 
        { 
            var plans = await _planRepository.GetAllAsync(cancellationToken);
            return View(plans);
        }
    }
}
