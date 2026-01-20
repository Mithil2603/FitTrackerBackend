namespace FitTrackerBackend.Domain.Entities
{
    public class WeightEntriesModel
    {
        public int Id { get; set; }

        // Foreign Key (UsersModel.cs)
        public Guid UserId { get; set; }

        // Navigation Property
        public UsersModel User { get; set; } = null!;

        public decimal WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}
