using FitTrackerBackend.Application.Enums;

namespace FitTrackerBackend.Application.DTOs
{
    public class AddFoodDTO
    {
        public string FoodName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public FoodQuantityUnit Unit { get; set; }

        public int Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbs { get; set; }
        public decimal Fat { get; set; }
    }
}
