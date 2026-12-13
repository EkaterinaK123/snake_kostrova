using snake_game;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace snake_game
{
    /// <summary>
    /// Отвечает за отрисовку игрового поля.
    /// Использует <see cref="Dictionary{FoodType, Color}"/> для цветов еды.
    /// </summary>
    public class GameRenderer
    {
        private readonly Dictionary<FoodType, Color> _foodColors = new Dictionary<FoodType, Color>
        {
            { FoodType.Normal, Color.FromArgb(255, 70, 70) },
            { FoodType.Golden, Color.FromArgb(255, 215, 0) },
            { FoodType.Scissors, Color.FromArgb(200, 200, 220) },
            { FoodType.Freeze, Color.FromArgb(80, 220, 255) },
            { FoodType.Ghost, Color.FromArgb(180, 100, 255) }
        };

        private int _portalPulse = 0;

        /// <summary>Размер клетки в пикселях.</summary>
        public int Cell { get; set; } = 25;

        /// <summary>Обновляет анимацию порталов.</summary>
        public void Pulse() => _portalPulse = (_portalPulse + 1) % 10;

        /// <summary>
        /// Полная отрисовка поля.
        /// </summary>
        public void Render(Graphics g, Panel panel, GameEngine engine, bool paused)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var bgBrush = new LinearGradientBrush(
                panel.ClientRectangle, Color.FromArgb(18, 22, 32), Color.FromArgb(28, 35, 50), 45f))
                g.FillRectangle(bgBrush, panel.ClientRectangle);

            DrawGrid(g, engine.Field);
            DrawWalls(g, engine.Field);
            DrawPortals(g, engine.Field);
            DrawFoods(g, engine.Foods);
            DrawSnake(g, engine);

            if (engine.IsGameOver) DrawOverlay(g, panel, "GAME OVER", Brushes.Red, "Нажмите R для рестарта");
            else if (paused) DrawOverlay(g, panel, "ПАУЗА", Brushes.Yellow, null);
        }

        private void DrawGrid(Graphics g, GameField field)
        {
            using (var pen = new Pen(Color.FromArgb(35, 42, 58)))
            {
                for (int x = 0; x <= field.Width; x++)
                    g.DrawLine(pen, x * Cell, 0, x * Cell, field.Height * Cell);
                for (int y = 0; y <= field.Height; y++)
                    g.DrawLine(pen, 0, y * Cell, field.Width * Cell, y * Cell);
            }
        }

        private void DrawWalls(Graphics g, GameField field)
        {
            foreach (var w in field.Walls)
            {
                var rect = new Rectangle(w.X * Cell, w.Y * Cell, Cell, Cell);
                using (var brush = new LinearGradientBrush(rect,
                    Color.FromArgb(80, 90, 110), Color.FromArgb(50, 58, 75), 90f))
                    g.FillRectangle(brush, rect);
                using (var pen = new Pen(Color.FromArgb(100, 110, 130), 1))
                    g.DrawRectangle(pen, rect);
            }
        }

        private void DrawPortals(Graphics g, GameField field)
        {
            foreach (var p in field.Portals)
            {
                int offset = _portalPulse % 5;
                int size = Math.Max(2, Cell - 6 - offset * 2);
                using (var brush = new SolidBrush(Color.FromArgb(180, 0, 200, 255)))
                    g.FillEllipse(brush, p.X * Cell + 3 + offset, p.Y * Cell + 3 + offset, size, size);
                using (var pen = new Pen(Color.White, 2))
                    g.DrawEllipse(pen, p.X * Cell + 3 + offset, p.Y * Cell + 3 + offset, size, size);
            }
        }

        private void DrawFoods(Graphics g, System.Collections.Generic.List<Food> foods)
        {
            foreach (var f in foods)
            {
                var rect = new Rectangle(f.Pos.X * Cell + 3, f.Pos.Y * Cell + 3, Cell - 6, Cell - 6);
                using (var b = new SolidBrush(_foodColors[f.Type])) g.FillEllipse(b, rect);
                using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1.5f)) g.DrawEllipse(pen, rect);
            }
        }

        private void DrawSnake(Graphics g, GameEngine engine)
        {
            bool ghost = DateTime.Now < engine.GhostUntil;
            int i = 0;
            foreach (var seg in engine.Snake.Body)
            {
                Color c = i == 0 ? Color.FromArgb(80, 255, 120)
                        : ghost ? Color.FromArgb(120, 100, 255, 120)
                        : Color.FromArgb(40, 200, 80);
                var rect = new Rectangle(seg.X * Cell + 1, seg.Y * Cell + 1, Cell - 2, Cell - 2);
                using (var b = new SolidBrush(c)) g.FillRectangle(b, rect);
                if (i == 0) using (var pen = new Pen(Color.White, 2)) g.DrawRectangle(pen, rect);
                i++;
            }
        }

        private void DrawOverlay(Graphics g, Panel panel, string title, Brush titleBrush, string subtitle)
        {
            using (var overlay = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                g.FillRectangle(overlay, panel.ClientRectangle);

            using (var f = new Font("Segoe UI", 40, FontStyle.Bold))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(title, f, titleBrush, new RectangleF(0, panel.Height / 2f - 80, panel.Width, 80), sf);
            }

            if (subtitle != null)
            {
                using (var f = new Font("Segoe UI", 16))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(subtitle, f, Brushes.White, new RectangleF(0, panel.Height / 2f + 20, panel.Width, 40), sf);
                }
            }
        }
    }
}