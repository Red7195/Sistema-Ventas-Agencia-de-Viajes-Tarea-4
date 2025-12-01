using Sistema_de_Agencia_de_Viajes.Aplicacion;
using System;
using System.Windows.Forms;

namespace Sistema_de_Agencia_de_Viajes
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormAgenciaViajes());
        }
    }
}
