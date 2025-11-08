using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CajeroLitePOO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "CajeroLitePOO";

            // Crear usuarios de ejemplo
            var usuarios = new List<Usuario>
            {
                new Usuario(1001, "Jhosman Quimbay", 1234, 5000m),
                new Usuario(1002, "Wendy Lamus", 4321, 10000m)
            };

            var cajero = new Cajero(usuarios);

            Utilidades.MostrarEncabezado("CAJERO LITE POO");

            if (cajero.IniciarSesion())
            {
                cajero.MostrarMenu();
            }

            Console.WriteLine("\nGracias por usar CajeroLitePOO 💳");
        }
    }
}
