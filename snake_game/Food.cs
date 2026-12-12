using System.Drawing;

namespace snakeK
{
    public enum FoodType
    {
        Normal,
        Golden,
        Scissors,
        Freeze,
        Ghost
    }

    public class Food
    {
        public Point Pos { get; set; }
        public FoodType Type { get; set; }
        public int Score { get; set; }
        public int Life { get; set; }
    }
}
