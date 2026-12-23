namespace GymMangmentSystemB01.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
       
        #region RelationShips
        public ICollection<MemberShip> MemberSubscriptions { get; set; } = new HashSet<MemberShip>();

        #endregion
    }
}
