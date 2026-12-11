using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnakeGame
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
}  