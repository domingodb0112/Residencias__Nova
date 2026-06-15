using System;
using System.Windows.Forms;

namespace ResidenciasNova
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Inicializa y crea tablas en hotel.db
            Database.Initialize();

            Application.Run(new FormPrincipal()); // o el formulario inicial que uses
        }
    }
}using System;
using System.Windows.Forms;

namespace ResidenciasNova
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Inicializa y crea tablas en hotel.db
            Database.Initialize();

            Application.Run(new FormPrincipal()); // o el formulario inicial que uses
        }
    }
}