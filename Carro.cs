using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA___PARCIAL
{
    class Carro : IVehiculo
    {
        public void Encender()
        {
            Console.WriteLine("El carro encendió con llave.");
        }

        public void Apagar()
        {
            Console.WriteLine("El carro se apagó.");
        }
    }
}
