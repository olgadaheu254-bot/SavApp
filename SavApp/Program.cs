using System;
using System.Windows.Forms;

namespace SavApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Database.Initialiser();

            ApplicationConfiguration.Initialize();
            Application.Run(new FormConnexion());
        }
    }
}
