using System;
using System.Windows.Forms;

namespace ConversorTemperaturaWinForms_ProUnits_FIX
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
