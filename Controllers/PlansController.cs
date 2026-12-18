using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
       private readonly GymDbContext _context = new GymDbContext();
        public PlansController(GymDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index() 
        {
            var plans = await _context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
