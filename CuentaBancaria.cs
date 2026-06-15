using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA___PARCIAL
{
    class CuentaBancaria
    {
        // atributo privado (encapsulado)
        private decimal saldo = 0;

        public void Depositar(decimal monto)
        {
            saldo = saldo + monto;
            Console.WriteLine("Depósito realizado: " + monto);
        }

        public void ObtenerSaldo()
        {
            Console.WriteLine("Saldo actual: " + saldo);
        }
    }
}
