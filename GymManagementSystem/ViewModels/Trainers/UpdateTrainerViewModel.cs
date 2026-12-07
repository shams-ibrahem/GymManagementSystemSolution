using GymManagementSystem.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Trainers
{
    public class UpdateTrainerViewModel
    {
        public string? Name { get; set; }
        [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = default!;
        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Enter a valid Egyptian mobile number")] public string Phone { get; set; } = default!;
        [Required, Range(1, 9000)] public int BuildingNumber { get; set; }
        [Required, StringLength(100, MinimumLength = 2), RegularExpression(@"^[a-zA-Z\s]+$")] public string City { get; set; } = default!;
        [Required, StringLength(150, MinimumLength = 2), RegularExpression(@"^[a-zA-Z\s]+$")] public string Street { get; set; } = default!;
        [Required, EnumDataType(typeof(Specialties))] public Specialties Specialties { get; set; }
    }
}
