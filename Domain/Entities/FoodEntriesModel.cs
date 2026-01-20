namespace FitTrackerBackend.Domain.Entities
{
    public class FoodEntriesModel
    {
        public int Id { get; set; }

        // Foreign Key (UsersModel.cs)
        public Guid UserId { get; set; }
        public UsersModel User { get; set; } = null!;

        public required string FoodName { get; set; }
        public int Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fat { get; set; }
        public decimal Quantity { get; set; }
        public DateTime LoggedAt { get; set; }
    }
}
