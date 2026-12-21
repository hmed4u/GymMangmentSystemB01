using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemB01.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        #region RelationShips
        public ICollection<MemberShip> PlanSubscriptions { get; set; } = new HashSet<MemberShip>();

        #endregion
    }
}
