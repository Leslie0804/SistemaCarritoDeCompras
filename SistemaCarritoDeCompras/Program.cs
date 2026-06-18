using System;
using System.Windows.Forms;

namespace SistemaCarritoCompras.WF
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormInicio());
        }
    }
}