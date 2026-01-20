namespace FitTrackerBackend.Domain.Entities
{
    public class ExerciseEntriesModel
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }
        public UsersModel User { get; set; } = null!;

        public required string ExerciseName { get; set; }

        public int CaloriesBurned { get; set; } // kcal
        public int DurationSeconds { get; set; } // total seconds

        public DateTime LoggedAt { get; set; }
    }
}
