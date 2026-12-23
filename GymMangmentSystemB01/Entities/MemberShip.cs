using System.ComponentModel.DataAnnotations.Schema;

namespace GymMangmentSystemB01.Entities
{
    public class MemberShip : BaseEntity
    {
        public int PlanId { get; set; }
        public Plan Plan { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [NotMapped]
        public string status => StartDate > DateTime.UtcNow ? "Upcoming" : EndDate > DateTime.UtcNow ? "Active" : "Expired";
    }
}