using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace snake_game
{
    /// <summary>
    /// Игровой движок: связывает змейку, поле, еду и правила.
    /// </summary>
    public class GameEngine
    {
        private readonly FoodSpawner _spawner = new FoodSpawner();
        private readonly LevelLoader _levelLoader = new LevelLoader();
        private readonly Random _rnd = new Random();

        /// <summary>Змейка.</summary>
        public Snake Snake { get; } = new Snake();

        /// <summary>Игровое поле.</summary>
        public GameField Field { get; } = new GameField();

        /// <summary>Список еды.</summary>
        public List<Food> Foods { get; } = new List<Food>();

        /// <summary>Текущий счёт.</summary>
        public int Score { get; private set; }

        /// <summary>Флаг окончания игры.</summary>
        public bool IsGameOver { get; private set; }

        /// <summary>Время окончания ускорения.</summary>
        public DateTime BoostUntil { get; private set; } = DateTime.MinValue;

        /// <summary>Время окончания заморозки.</summary>
        public DateTime FreezeUntil { get; private set; } = DateTime.MinValue;

        /// <summary>Время окончания призрака.</summary>
        public DateTime GhostUntil { get; private set; } = DateTime.MinValue;

        /// <summary>Текущая скорость (интервал таймера).</summary>
        public int Speed { get; set; } = 180;

        /// <summary>Базовая скорость сложности.</summary>
        public int BaseSpeed { get; private set; } = 180;

        /// <summary>Множитель ускорения.</summary>
        public double SpeedFactor { get; private set; } = 0.97;

        /// <summary>Индекс уровня.</summary>
        public int LevelIndex { get; private set; }

        /// <summary>Событие: съедена обычная еда.</summary>
        public event Action AteNormal;

        /// <summary>Событие: съеден бонус.</summary>
        public event Action AteBonus;

        /// <summary>Событие: вход в портал.</summary>
        public event Action EnteredPortal;

        /// <summary>Событие: игра окончена.</summary>
        public event Action GameEnded;

        /// <summary>
        /// Загружает уровень.
        /// </summary>
        public void LoadLevel(int levelIndex, int difficulty)
        {
            var (bs, sf, w, h) = LevelLoader.GetDifficulty(difficulty);
            BaseSpeed = bs;
            SpeedFactor = sf;
            Speed = bs;
            LevelIndex = levelIndex;

            Field.Resize(w, h);
            _levelLoader.Apply(Field, levelIndex);

            Snake.Reset(new Point(5, 5), 3);
            Foods.Clear();
            Score = 0;
            IsGameOver = false;
            BoostUntil = FreezeUntil = GhostUntil = DateTime.MinValue;

            _spawner.SpawnNormal(Field, Snake, Foods);
        }

        /// <summary>
        /// Выполняет один игровой тик.
        /// </summary>
        public void Tick()
        {
            if (IsGameOver) return;

            Point nh = new Point(Snake.Head.X + Snake.Direction.X, Snake.Head.Y + Snake.Direction.Y);

            if (Field.IsPortal(nh))
            {
                nh = Field.GetPairedPortal(nh);
                EnteredPortal?.Invoke();
            }

            if (Field.IsOutside(nh))
            {
                if (Field.Wrap) nh = Field.ApplyWrap(nh);
                else { EndGame(); return; }
            }

            if (Field.IsWall(nh)) { EndGame(); return; }

            bool ghost = DateTime.Now < GhostUntil;
            if (!ghost && Snake.Occupies(nh)) { EndGame(); return; }

            Food eaten = Foods.FirstOrDefault(f => f.Pos == nh);
            Snake.Move(nh, eaten != null);

            if (eaten != null)
            {
                Score += eaten.Score;
                Foods.Remove(eaten);
                ApplyBonus(eaten);
                if (eaten.Type == FoodType.Normal)
                {
                    Speed = Math.Max(50, (int)(Speed * SpeedFactor));
                    _spawner.SpawnNormal(Field, Snake, Foods);
                    AteNormal?.Invoke();
                }
            }

            for (int i = Foods.Count - 1; i >= 0; i--)
                if (Foods[i].DecLife()) Foods.RemoveAt(i);
        }

        /// <summary>
        /// Спавнит бонус (вызывается таймером).
        /// </summary>
        public void SpawnBonus()
        {
            if (IsGameOver) return;
            _spawner.SpawnBonus(Field, Snake, Foods);
        }

        /// <summary>
        /// Применяет эффект еды.
        /// </summary>
        private void ApplyBonus(Food f)
        {
            AteBonus?.Invoke();
            switch (f.Type)
            {
                case FoodType.Golden:
                    BoostUntil = DateTime.Now.AddSeconds(5);
                    Speed = Math.Max(50, Speed - 50);
                    break;
                case FoodType.Scissors:
                    Snake.Shrink(Math.Min(3, Snake.Length - 1));
                    break;
                case FoodType.Freeze:
                    FreezeUntil = DateTime.Now.AddSeconds(5);
                    Speed = BaseSpeed * 2;
                    break;
                case FoodType.Ghost:
                    GhostUntil = DateTime.Now.AddSeconds(5);
                    break;
            }
        }

        /// <summary>
        /// Завершает игру.
        /// </summary>
        private void EndGame()
        {
            IsGameOver = true;
            GameEnded?.Invoke();
        }
    }
}