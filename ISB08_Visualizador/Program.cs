using System;
using System.Windows.Forms;

namespace ISB08_Visualizador
{
    /// <summary>
    /// Punto de entrada de la aplicación.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Configuración estándar de una aplicación Windows Forms (.NET 8)
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}
