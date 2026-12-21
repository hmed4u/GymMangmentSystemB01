using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemB01.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; }

        [Required(ErrorMessage = "Description Is Required")]
        [Length(10, 500, ErrorMessage = "Description Must Be Between 10 and 500 ")]
        public string Description { get; set; }

        [Display(Name = "Duration [In Days]")]
        [Required(ErrorMessage = "Duration Is Required")]
        [Range(1, 365, ErrorMessage = "DurationDays Must Be Between 1 and 365")]
        public int DurationDays { get; set; }

        [Display(Name = "Price [EGP]")]
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1, 1000, ErrorMessage = "Price Must Be Between 0.1 and 1000")]
        public decimal Price { get; set; }
    }
}
