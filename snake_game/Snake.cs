using System;
using System.Collections.Generic;
using System.Drawing;

namespace snake_game
{
    /// <summary>
    /// Класс змейки: хранит сегменты и управляет движением.
    /// Использует <see cref="LinkedList{Point}"/> для O(1) вставки в голову и удаления хвоста.
    /// </summary>
    public class Snake
    {
        private readonly LinkedList<Point> _body = new LinkedList<Point>();
        private readonly HashSet<Point> _occupied = new HashSet<Point>();

        /// <summary>Голова змейки.</summary>
        public Point Head => _body.First.Value;

        /// <summary>Количество сегментов.</summary>
        public int Length => _body.Count;

        /// <summary>Все сегменты в порядке от головы к хвосту.</summary>
        public IReadOnlyCollection<Point> Body => _body;

        /// <summary>Направление движения.</summary>
        public Point Direction { get; set; } = snake_game.Direction.Right;
        /// <summary>
        /// Сбрасывает змейку в начальное состояние.
        /// </summary>
        /// <param name="start">Позиция головы.</param>
        /// <param name="length">Длина змейки.</param>
        public void Reset(Point start, int length = 3)
        {
            _body.Clear();
            _occupied.Clear();
            for (int i = 0; i < length; i++)
            {
                var p = new Point(start.X - i, start.Y);
                _body.AddLast(p);
                _occupied.Add(p);
            }
            Direction = snake_game.Direction.Right;
        }

        /// <summary>
        /// Проверяет, занимает ли змейка клетку.
        /// </summary>
        /// <param name="p">Проверяемая точка.</param>
        /// <returns>true, если клетка занята змейкой.</returns>
        public bool Occupies(Point p) => _occupied.Contains(p);

        /// <summary>
        /// Двигает змейку в новую позицию головы.
        /// </summary>
        /// <param name="newHead">Новая позиция головы.</param>
        /// <param name="grow">true — не удалять хвост (рост).</param>
        public void Move(Point newHead, bool grow)
        {
            _body.AddFirst(newHead);
            _occupied.Add(newHead);
            if (!grow)
            {
                var tail = _body.Last.Value;
                _body.RemoveLast();
                _occupied.Remove(tail);
            }
        }

        /// <summary>
        /// Срезает хвост на указанное количество сегментов.
        /// </summary>
        /// <param name="count">Сколько сегментов удалить.</param>
        public void Shrink(int count)
        {
            for (int i = 0; i < count && _body.Count > 1; i++)
            {
                var tail = _body.Last.Value;
                _body.RemoveLast();
                _occupied.Remove(tail);
            }
        }
    }
}