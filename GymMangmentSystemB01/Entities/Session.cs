namespace GymMangmentSystemB01.Entities
{
    public class Session : BaseEntity
    {
        public int Capacity { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        #region RelationShips
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
        #endregion
    }
}
