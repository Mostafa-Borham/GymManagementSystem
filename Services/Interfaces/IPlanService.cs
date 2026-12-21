using GymManagementSystem.ViewModels.Plan;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        public Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken ct = default);

        public Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default);

        public Task<bool> ToggleActivateAsync(int id, CancellationToken ct = default);
    }
}
