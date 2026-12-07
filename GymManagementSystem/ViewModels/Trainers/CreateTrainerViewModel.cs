using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required, StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = default!;

        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian mobile number")]
        public string Phone { get; set; } = default!;

        [Required, DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required, EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; }

        [Required, Range(1, 9000)]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string City { get; set; } = default!;

        [Required, StringLength(150, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string Street { get; set; } = default!;

        [Required, EnumDataType(typeof(Specialties))]
        public Specialties Specialties { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Hire date")]
        public DateTime HireDate { get; set; } = DateTime.Today;
    }
}
