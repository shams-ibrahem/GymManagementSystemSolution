using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
        public Specialties Specialties { get; set; }
        public string Address { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public DateTime HireDate { get; set; }
    }
}
