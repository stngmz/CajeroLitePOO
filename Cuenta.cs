using System;

namespace CajeroLitePOO
{

    public class Cuenta
    {
        public decimal Saldo { get; private set; }  // Esto es para solo lectura publicaaaa

        // Constructor que acepta un saldo inicial
        public Cuenta(decimal saldoInicial)
        {
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto > 0)  // Condicion para el monto
            {
                Saldo += monto;
                Console.WriteLine($"Depósito exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.WriteLine("Monto inválido.");
            }
        }

        public void Retirar(decimal monto)
        {
            if (monto > 0 && monto <= Saldo)
            {
                Saldo -= monto;
                Console.WriteLine($"Retiro exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.WriteLine("Operación inválida. Fondos insuficientes.");
            }
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo disponible: {Saldo:C}");
        }
    }
}