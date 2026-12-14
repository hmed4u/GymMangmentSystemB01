using GymMangmentSystemB01.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystemB01.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _dbContext = new();
        public async Task<IActionResult> Index() 
        { 
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync();
            return View(plans);
        }

    }
}
