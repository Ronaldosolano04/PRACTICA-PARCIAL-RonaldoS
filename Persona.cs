using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA___PARCIAL
{
    class Persona
    {
        // Propiedades
        public string Nombre { get; set; }
        public int Edad { get; set; }

        // Constructor
        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }

        // Método
        public void Presentarse()
        {
            Console.WriteLine("Hola, mi nombre es Joan " + Nombre + " y tengo " + Edad + " años.");
        }
    }
}
