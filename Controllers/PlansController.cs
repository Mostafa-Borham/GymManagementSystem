using GymManagementSystem.Repositories.Clases;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanRepository _planRepository;

        public PlansController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index() 
        {
            var plans = await _planRepository.GetAllPlansAsync();
            return View(plans);
        }
    }
}
