using System;
using System.Windows.Forms;

namespace game_snake
{
    /// <summary>
    /// Точка входа приложения.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главный метод. Запускает главную форму игры.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}