using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace snake_game
{
    /// <summary>
    /// Отвечает за появление еды на поле.
    /// Использует <see cref="Dictionary{FoodType, int}"/> для очков за тип еды.
    /// </summary>
    public class FoodSpawner
    {
        private readonly Random _rnd = new Random();
        private readonly Dictionary<FoodType, int> _scores = new Dictionary<FoodType, int>
        {
            { FoodType.Normal, 10 },
            { FoodType.Golden, 20 },
            { FoodType.Scissors, 10 },
            { FoodType.Freeze, 10 },
            { FoodType.Ghost, 10 }
        };

        /// <summary>
        /// Спавнит обычную еду.
        /// </summary>
        /// <param name="field">Игровое поле.</param>
        /// <param name="snake">Змейка.</param>
        /// <param name="foods">Список еды.</param>
        public void SpawnNormal(GameField field, Snake snake, List<Food> foods)
        {
            var p = FindFreeCell(field, snake, foods);
            if (p.X >= 0)
                foods.Add(new Food { Pos = p, Type = FoodType.Normal, Score = 10, Life = -1 });
        }

        /// <summary>
        /// Спавнит случайный бонус.
        /// </summary>
        public void SpawnBonus(GameField field, Snake snake, List<Food> foods)
        {
            if (foods.Count(f => f.Type != FoodType.Normal) >= 3) return;

            int r = _rnd.Next(4);
            FoodType t = r == 0 ? FoodType.Golden
                       : r == 1 ? FoodType.Scissors
                       : r == 2 ? FoodType.Freeze
                       : FoodType.Ghost;

            var p = FindFreeCell(field, snake, foods);
            if (p.X >= 0)
                foods.Add(new Food { Pos = p, Type = t, Score = _scores[t], Life = 60 });
        }

        /// <summary>
        /// Ищет свободную клетку.
        /// </summary>
        public Point FindFreeCell(GameField field, Snake snake, List<Food> foods)
        {
            for (int i = 0; i < 2000; i++)
            {
                int minX = field.Wrap ? 0 : 1;
                int minY = field.Wrap ? 0 : 1;
                int maxX = field.Wrap ? field.Width : field.Width - 1;
                int maxY = field.Wrap ? field.Height : field.Height - 1;

                var p = new Point(_rnd.Next(minX, maxX), _rnd.Next(minY, maxY));
                if (snake.Occupies(p)) continue;
                if (field.IsWall(p) || field.IsPortal(p)) continue;
                if (foods.Any(f => f.Pos == p)) continue;
                return p;
            }
            return new Point(-1, -1);
        }
    }
}