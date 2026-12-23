namespace GymMangmentSystemB01.ViewModels.MemberViewModela
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string Address { get; set; }
        public string DateOfBirth { get; set; }
        public string? PlanName { get; set; }
        public string? MemberShipStatus  { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
    }
}
