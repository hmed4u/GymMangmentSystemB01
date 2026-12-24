using GymMangmentSystemB01.ViewModels.PlanViewModels;

namespace GymMangmentSystemB01.IServices
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellationToken = default);
        public Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken cancellationToken = default);
        public Task<bool> UpdateAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken = default);
        public Task<bool> ToggleActivationAsync(int id, CancellationToken cancellationToken = default);
    }
}
