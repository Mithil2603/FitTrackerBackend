namespace FitTrackerBackend.Domain.Entities
{
    public class DailyCaloriesModel
    {
        public int Id { get; set; }

        // Foreign Key (UsersModel Id)
        public Guid UserId { get; set; }
        public UsersModel User { get; set; } = null!;

        public DateOnly Date { get; set; }

        // User Calories data
        public int TargetCalories { get; set; }
        public int ConsumedCalories { get; set; }
        public int BurnedCalories { get; set; }

        // storing the created time
        public DateTime CreatedAt { get; set; }
    }
}
