using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string PlanName { get; set; } = default!;

        [Required(ErrorMessage = "Description is requested")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = " Description must be between 5 and 200 characters")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Duration is requested")]
        [Range(1, 365, ErrorMessage = "Duration must be betwwn 1 and 365 days")]
        [Display(Name = "Duration (days)")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price is requested")]
        [Range(0.01, 10000, ErrorMessage = "Price must be grater than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

    }
}
