using System;
using System.Windows.Forms;
using PixelBartenderGame.UI;
using PixelBartenderGame.Core;

namespace PixelBartenderGame
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainWindow());
        }
    }
}
