using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA___PARCIAL
{
    class Motocicleta : IVehiculo
    {
        public void Encender()
        {
            Console.WriteLine("La motocicleta encendió con botón.");
        }

        public void Apagar()
        {
            Console.WriteLine("La motocicleta se apagó.");
        }
    }
}
