using System;
using System.Windows.Forms;

namespace ResidenciasNova
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1) Crear/actualizar la base de datos
            Database.Initialize();

            // 2) Configuración típica de WinForms
            ApplicationConfiguration.Initialize();

            // 3) Arrancar con el MENÚ PRINCIPAL
            Application.Run(new FormMenuPrincipal());
        }
    }
}
