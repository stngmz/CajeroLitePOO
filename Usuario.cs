using System;

namespace CajeroLitePOO
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Pin { get; private set; }
        public Cuenta Cuenta { get; set; }

        // Constructor que acepta los 4 argumentos requeridos
        public Usuario(int idUsuario, string nombre, int pin, decimal saldoInicial)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Pin = pin.ToString();
            Cuenta = new Cuenta(saldoInicial);
        }

        public bool ValidarAcceso(string pinIngresado)
        {
            return Pin == pinIngresado;
        }

        public void CambiarPin(string pinActual, string nuevoPin)
        {
            if (Pin == pinActual)
            {
                Pin = nuevoPin;
            }
        }
    }
}