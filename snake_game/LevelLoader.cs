using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Загружает уровни (стены, порталы, размер поля).
    /// </summary>
    public class LevelLoader
    {
        /// <summary>
        /// Применяет уровень к полю.
        /// </summary>
        /// <param name="field">Поле.</param>
        /// <param name="levelIndex">Индекс уровня (0–2).</param>
        public void Apply(GameField field, int levelIndex)
        {
            if (levelIndex == 0)
            {
                field.Wrap = true;
                return;
            }

            field.Wrap = false;
            for (int x = 0; x < field.Width; x++)
            {
                field.AddWall(new Point(x, 0));
                field.AddWall(new Point(x, field.Height - 1));
            }
            for (int y = 0; y < field.Height; y++)
            {
                field.AddWall(new Point(0, y));
                field.AddWall(new Point(field.Width - 1, y));
            }

            if (levelIndex == 2)
            {
                for (int x = 3; x < field.Width / 2 - 2; x++)
                    field.AddWall(new Point(x, 4));
                for (int x = field.Width / 2 + 2; x < field.Width - 3; x++)
                    field.AddWall(new Point(x, field.Height - 5));
                for (int y = 4; y < field.Height - 5; y++)
                    if (y < field.Height / 2 - 2 || y > field.Height / 2 + 2)
                        field.AddWall(new Point(field.Width / 2, y));

                field.AddPortal(new Point(2, 2));
                field.AddPortal(new Point(field.Width - 3, field.Height - 3));
            }
        }

        /// <summary>
        /// Возвращает название уровня.
        /// </summary>
        public string GetName(int levelIndex)
        {
            switch (levelIndex)
            {
                case 0: return "🌍 Уровень 1: Открытое поле";
                case 1: return "🏟 Уровень 2: Замкнутая арена";
                default: return "🌀 Уровень 3: Лабиринт + порталы";
            }
        }

        /// <summary>
        /// Возвращает параметры сложности по индексу.
        /// </summary>
        /// <param name="difficulty">0 — легко, 1 — средне, 2 — сложно.</param>
        /// <returns>Кортеж (baseSpeed, speedFactor, gridW, gridH).</returns>
        public static (int baseSpeed, double speedFactor, int gridW, int gridH) GetDifficulty(int difficulty)
        {
            switch (difficulty)
            {
                case 0: return (250, 0.99, 20, 15);
                case 2: return (120, 0.95, 30, 25);
                default: return (180, 0.97, 25, 20);
            }
        }
    }
}