using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Хранит направления движения змейки и операции над ними.
    /// </summary>
    public static class Direction
    {
        /// <summary>Вверх (0, -1).</summary>
        public static readonly Point Up = new Point(0, -1);

        /// <summary>Вниз (0, 1).</summary>
        public static readonly Point Down = new Point(0, 1);

        /// <summary>Влево (-1, 0).</summary>
        public static readonly Point Left = new Point(-1, 0);

        /// <summary>Вправо (1, 0).</summary>
        public static readonly Point Right = new Point(1, 0);

        /// <summary>
        /// Проверяет, является ли направление противоположным текущему.
        /// </summary>
        /// <param name="current">Текущее направление.</param>
        /// <param name="next">Проверяемое направление.</param>
        /// <returns>true, если направления противоположны.</returns>
        public static bool IsOpposite(Point current, Point next)
        {
            return current.X == -next.X && current.Y == -next.Y;
        }

        /// <summary>
        /// Возвращает направление по коду клавиши.
        /// </summary>
        /// <param name="key">Код клавиши.</param>
        /// <param name="result">Направление, если распознано.</param>
        /// <returns>true, если клавиша соответствует направлению.</returns>
        public static bool TryFromKey(System.Windows.Forms.Keys key, out Point result)
        {
            switch (key)
            {
                case System.Windows.Forms.Keys.Up: result = Up; return true;
                case System.Windows.Forms.Keys.Down: result = Down; return true;
                case System.Windows.Forms.Keys.Left: result = Left; return true;
                case System.Windows.Forms.Keys.Right: result = Right; return true;
                default: result = Point.Empty; return false;
            }
        }
    }
}