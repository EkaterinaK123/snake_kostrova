using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace snake_game
{
    /// <summary>Типы еды и бонусов.</summary>
    public enum FoodType
    {
        /// <summary>Обычная еда — рост на 1 сегмент.</summary>
        Normal,
        /// <summary>Золотое яблоко — очки и ускорение.</summary>
        Golden,
        /// <summary>Ножницы — укорачивают хвост.</summary>
        Scissors,
        /// <summary>Заморозка — замедление.</summary>
        Freeze,
        /// <summary>Призрак — проход сквозь хвост.</summary>
        Ghost
    }

    /// <summary>Объект на игровом поле: еда или бонус.</summary>
    public class Food
    {
        /// <summary>Клетка поля, где находится объект.</summary> 
        public Point Pos { get; set; } 

        /// <summary>Тип объекта.</summary>
        public FoodType Type { get; set; }

        /// <summary>Очки за подбор.</summary>
        public int Score { get; set; }

        /// <summary>Оставшееся время жизни в тиках (-1 = бесконечно).</summary>
        public int Life { get; set; }
    }
}