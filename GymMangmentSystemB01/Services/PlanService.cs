using GymMangmentSystemB01.IRepositories;
using GymMangmentSystemB01.IServices;
using GymMangmentSystemB01.ViewModels.PlanViewModels;

namespace GymMangmentSystemB01.Services
{
    public class PlanService : IPlanService
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository _planRepository, IMemberShipRepository memberShipRepository)
        {
            this._planRepository = _planRepository;
            this._memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllAsync(CancellationToken cancellationToken) 
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);

            var planViewModels = plans.Select(p => new PlanViewModel    
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return planViewModels;
        }
        
        public async Task<UpdatePlanViewModel?> GetToUpdateAsync(int id, CancellationToken cancellationToken) 
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            
            if (plan is null || !plan.IsActive)
                return null;

            if (await HasCurrentMemberShipAsync(id, cancellationToken))
                return null;

            var UpdatedPlan = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return UpdatedPlan;

        }
   
        public async Task<bool> UpdateAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMemberShipAsync(id, cancellationToken))
                return false;

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(cancellationToken) > 0;
            
            return result;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);
            
            if (plan is null || (plan.IsActive && await HasCurrentMemberShipAsync(id, cancellationToken)))
                return false;

            plan.IsActive = !plan.IsActive;

           return await _planRepository.UpdateAsync(cancellationToken) > 0;
        }   

        #region Helper Method

        private async Task<bool> HasCurrentMemberShipAsync(int id, CancellationToken cancellationToken)
        {
           return await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, cancellationToken);
        }

        #endregion
    }
}
