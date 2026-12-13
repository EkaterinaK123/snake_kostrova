using System.Collections.Generic;
using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Игровое поле: размеры, стены, порталы.
    /// Использует <see cref="HashSet{Point}"/> для O(1) проверки занятости.
    /// </summary>
    public class GameField
    {
        private readonly HashSet<Point> _walls = new HashSet<Point>();
        private readonly HashSet<Point> _portals = new HashSet<Point>();
        private readonly List<Point> _portalList = new List<Point>();

        /// <summary>Ширина поля в клетках.</summary>
        public int Width { get; private set; } = 25;

        /// <summary>Высота поля в клетках.</summary>
        public int Height { get; private set; } = 20;

        /// <summary>Проходит ли змейка сквозь границы.</summary>
        public bool Wrap { get; set; }

        /// <summary>Стены поля.</summary>
        public IReadOnlyCollection<Point> Walls => _walls;

        /// <summary>Порталы (парные точки).</summary>
        public IReadOnlyList<Point> Portals => _portalList;

        /// <summary>
        /// Устанавливает размеры поля и очищает стены/порталы.
        /// </summary>
        public void Resize(int width, int height)
        {
            Width = width;
            Height = height;
            _walls.Clear();
            _portals.Clear();
            _portalList.Clear();
        }

        /// <summary>Добавляет стену.</summary>
        public void AddWall(Point p)
        {
            _walls.Add(p);
        }

        /// <summary>Добавляет портал (пары добавляются по порядку).</summary>
        public void AddPortal(Point p)
        {
            if (_portals.Add(p)) _portalList.Add(p);
        }

        /// <summary>Проверяет, является ли клетка стеной.</summary>
        public bool IsWall(Point p) => _walls.Contains(p);

        /// <summary>Проверяет, является ли клетка порталом.</summary>
        public bool IsPortal(Point p) => _portals.Contains(p);

        /// <summary>
        /// Возвращает парный портал для указанного.
        /// </summary>
        /// <param name="p">Портал.</param>
        /// <returns>Парный портал или p, если не найден.</returns>
        public Point GetPairedPortal(Point p)
        {
            for (int i = 0; i < _portalList.Count; i++)
            {
                if (_portalList[i] == p)
                {
                    int j = (i % 2 == 0) ? i + 1 : i - 1;
                    if (j >= 0 && j < _portalList.Count) return _portalList[j];
                }
            }
            return p;
        }

        /// <summary>
        /// Применяет «заворачивание» через границы.
        /// </summary>
        public Point ApplyWrap(Point p)
        {
            int x = (p.X + Width) % Width;
            int y = (p.Y + Height) % Height;
            return new Point(x, y);
        }

        /// <summary>Проверяет, находится ли точка за границами.</summary>
        public bool IsOutside(Point p) => p.X < 0 || p.X >= Width || p.Y < 0 || p.Y >= Height;
    }
}