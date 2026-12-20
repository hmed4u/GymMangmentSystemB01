using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemB01.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Description Is Required")]
        [Length(10, 500, ErrorMessage = "Description Must Be Between 10 and 500 ")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Duration Is Required")]
        [Range(1, 365, ErrorMessage = "DurationDays Must Be Between 1 and 365")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price Is Required")]
        [Range(0.1, 1000, ErrorMessage = "Price Must Be Between 0.1 and 1000")]
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        #region RelationShips
        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new HashSet<MemberShip>();

        #endregion
    }
}
