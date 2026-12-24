using GymMangmentSystemB01.Entities.Enum;
using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemB01.ViewModels.MemberViewModela
{
    public class UpdateMemberViewModel
    {
        public string? Name { get; set; }
        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email must be less than 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian phone number.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Building Number is required.")]
        [Range(1, 9000, ErrorMessage = "Building Number must be betwen 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be betwen 2 and 100")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contaion letters and spaces")]
        public string City { get; set; }
        [Required(ErrorMessage = "Street is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be betwen 2 and 150")]
        [RegularExpression(@"^[a-zA-Z0-9]\s+$", ErrorMessage = "Street can only contain letter, Number ")]
        public string Street { get; set; }
    }
}
