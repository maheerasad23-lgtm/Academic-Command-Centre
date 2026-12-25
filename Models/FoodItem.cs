using System;

namespace AcademicCommandCenter.Models
{
    public class FoodItem
    {
        public int LogID { get; set; }
        public int UserID { get; set; }
        public string FoodName { get; set; }
        public int Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fats { get; set; }
        public DateTime LogDate { get; set; }
    }
}