using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Clases;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {

        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index() 
        {
            var planViewModels = await _planService.GetAllPlansAsync();
            
       
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken )
        {
            var planViewModel = await _planService.GetPlanToUpdate(id, cancellationToken);
            if (planViewModel == null)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction(nameof(Index));
            }

            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken)
        {
            if(!ModelState.IsValid)
            {
                return View(updatedPlan);
            }
    

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, cancellationToken);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                TempData["ErrorMessage"] = "Failed to update the plan.";
                return View(updatedPlan);
            }
        }

        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivateAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status toggled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to toggle plan status. The plan may not exist or has active memberships.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
