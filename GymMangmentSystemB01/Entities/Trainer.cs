using GymMangmentSystemB01.Entities.Enum;

namespace GymMangmentSystemB01.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Speciality { get; set; }

        #region Relationships

        public ICollection<Session> TrainerSession { get; set; } = new HashSet<Session>();
        
        #endregion
    }
}
