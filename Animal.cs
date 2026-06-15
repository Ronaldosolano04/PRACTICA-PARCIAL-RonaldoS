using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA___PARCIAL
{
    class Animal
    {
        // virtual: permite que las clases hijas lo cambien
        public virtual void HacerSonido()
        {
            Console.WriteLine("Sonido de animal");
        }
    }
}
