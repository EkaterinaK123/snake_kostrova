using System.Collections.Generic;
using System.Linq;

namespace snake_game
{
    /// <summary>
    /// Таблица рекордов. Использует <see cref="SortedDictionary{int, string}"/>.
    /// </summary>
    public class HighScoreTable
    {
        private readonly SortedDictionary<int, string> _records = new SortedDictionary<int, string>();
        private int _nextId = 0;

        /// <summary>Максимальный рекорд.</summary>
        public int Best => _records.Count == 0 ? 0 : _records.Keys.Max();

        /// <summary>
        /// Добавляет результат.
        /// </summary>
        /// <param name="score">Очки.</param>
        /// <param name="name">Имя игрока (по умолчанию «Игрок»).</param>
        public void Add(int score, string name = "Игрок")
        {
            _records[_nextId++] = $"{name}: {score}";
        }

        /// <summary>
        /// Возвращает топ-N результатов.
        /// </summary>
        public IEnumerable<string> GetTop(int n)
        {
            return _records.OrderByDescending(kv => kv.Key).Take(n).Select(kv => kv.Value); 
        }
    }
}