using System;
using System.Windows.Forms;

namespace лаба1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Включение стандартных визуальных стилей Windows.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запуск главной формы приложения.
            Application.Run(new Form1());
        }
    }
}