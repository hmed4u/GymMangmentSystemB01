using GymMangmentSystemB01.ViewModels.PlanViewModels;

namespace GymMangmentSystemB01.IServices
{
    public interface IPlanService
    {
        public Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellationToken);
        public Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken cancellationToken);
        public Task<bool> UpdateAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken);
        public Task<bool> ToggleActivationAsync(int id, CancellationToken cancellationToken);
    }
}
