using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Тип еды на игровом поле.
    /// </summary>
    public enum FoodType
    {
        /// <summary>Обычная еда (+10).</summary>
        Normal,

        /// <summary>Золотая еда (+20, ускорение).</summary>
        Golden,

        /// <summary>Серебряная еда (срезает хвост).</summary>
        Scissors,

        /// <summary>Голубая еда (заморозка).</summary>
        Freeze,

        /// <summary>Фиолетовая еда (призрак).</summary>
        Ghost
    }

    /// <summary>
    /// Объект еды на поле.
    /// </summary>
    public class Food
    {
        /// <summary>Позиция еды в координатах сетки.</summary>
        public Point Pos { get; set; }

        /// <summary>Тип еды.</summary>
        public FoodType Type { get; set; }

        /// <summary>Очки за поедание.</summary>
        public int Score { get; set; }

        /// <summary>Оставшееся время жизни в тиках (-1 — бесконечно).</summary>
        public int Life { get; set; }

        /// <summary>
        /// Уменьшает время жизни на 1.
        /// </summary>
        /// <returns>true, если еда должна исчезнуть.</returns>
        public bool DecLife()
        {
            if (Life < 0) return false;
            Life--;
            return Life <= 0;
        }
    }
}