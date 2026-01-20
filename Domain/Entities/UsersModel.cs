using FitTrackerBackend.Domain.Enums;

namespace FitTrackerBackend.Domain.Entities
{
    public class UsersModel
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public int HeightCm { get; set; }
        public DateTime BirthDate { get; set; }

        // Enums References
        public Gender Gender { get; set; }
        public ActivityLevel ActivityLevel { get; set; }
        public Goal Goal { get; set; }

        // Timestamp references
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
