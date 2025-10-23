using System;
using System.Windows.Forms;
using InventarioApp.Controllers;

namespace InventarioApp
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Primero probamos la conexión
            TestConexion.ProbarConexion();

            // Si todo va bien, abrimos el formulario principal
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
