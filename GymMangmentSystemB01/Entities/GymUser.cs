using GymMangmentSystemB01.Entities.Enum;

namespace GymMangmentSystemB01.Entities
{
    public class GymUser : BaseEntity
    {
        public  string  Name { get; set; }
        public  string  Phone { get; set; }
        public  string  Email { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
        public DateTime BirthDate { get; set; }

    }
}
