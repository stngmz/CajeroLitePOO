using System;
using System.Collections.Generic;

namespace CajeroLitePOO
{
    public class Cajero
    {
        private List<Usuario> usuarios;
        private Usuario usuarioActual;

        public Cajero(List<Usuario> listaUsuarios)
        {
            usuarios = listaUsuarios;
        }

        // Iniciar sesión
        public bool IniciarSesion()
        {
            Console.Write("Ingrese su ID de usuario: ");
            int id = Utilidades.LeerEntero();

            Console.Write("Ingrese su PIN: ");
            int pin = Utilidades.LeerEntero();

            foreach (var usuario in usuarios)
            {
                // Validar el ID y luego el PIN usando la firma correcta
                if (usuario.IdUsuario == id && usuario.ValidarAcceso(pin.ToString()))
                {
                    usuarioActual = usuario;
                    Console.WriteLine($"\n👋 Bienvenido, {usuario.Nombre}!\n");
                    return true;
                }
            }

            Console.WriteLine("❌ ID o PIN incorrecto.");
            return false;
        }

        // Cerrar sesión
        public void CerrarSesion()
        {
            Console.WriteLine($"\n👋 Hasta luego, {usuarioActual.Nombre}.\n");
            usuarioActual = null;
        }

        // Mostrar menú principal
        public void MostrarMenu()
        {
            int opcion;
            do
            {
                Utilidades.MostrarEncabezado("MENÚ PRINCIPAL");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Utilidades.LeerEntero();
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        usuarioActual.Cuenta.ConsultarSaldo();
                        break;
                    case 2:
                        Console.Write("Ingrese monto a depositar: ");
                        usuarioActual.Cuenta.Depositar(Utilidades.LeerDecimal());
                        break;
                    case 3:
                        Console.Write("Ingrese monto a retirar: ");
                        usuarioActual.Cuenta.Retirar(Utilidades.LeerDecimal());
                        break;
                    case 4:
                        Console.Write("Ingrese su PIN actual: ");
                        int pinActual = Utilidades.LeerEntero();
                        Console.Write("Ingrese nuevo PIN: ");
                        int nuevoPin = Utilidades.LeerEntero();
                        usuarioActual.CambiarPin(pinActual.ToString(), nuevoPin.ToString());
                        break;
                    case 5:
                        CerrarSesion();
                        break;
                    default:
                        Console.WriteLine("❌ Opción no válida.");
                        break;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 5);
        }
    }
}
