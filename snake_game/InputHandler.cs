using System.Drawing;
using System.Windows.Forms;

namespace snake_game
{
    /// <summary>
    /// Обрабатывает ввод с клавиатуры.
    /// </summary>
    public class InputHandler
    {
        /// <summary>
        /// Пытается получить новое направление из нажатой клавиши.
        /// </summary>
        public bool TryGetDirection(Keys key, Point current, out Point next)
        {
            // Добавляем snake_game. перед Direction, чтобы компилятор понял, 
            // что мы обращаемся к классу, а не к свойству.
            if (snake_game.Direction.TryFromKey(key, out next) && !snake_game.Direction.IsOpposite(current, next))
                return true;

            next = current;
            return false;
        }

        public bool IsRestart(Keys key) => key == Keys.R;
        public bool IsPause(Keys key) => key == Keys.P;
        public bool IsMenu(Keys key) => key == Keys.Escape;
        public bool IsStart(Keys key) => key == Keys.Space;
    }
}