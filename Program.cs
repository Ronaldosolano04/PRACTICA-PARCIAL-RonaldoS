namespace PRACTICA___PARCIAL
{
    class Program
    {
        static void Main(string[] args)
        {
            // Mostramos los integrantes apenas arranca el programa
            MostrarIntegrantes();
            Pausa();

            // Llamamos los ejercicios en orden
            Ejercicio1();
            Pausa();

            Ejercicio2();
            Pausa();

            Ejercicio3();
            Pausa();

            Ejercicio4();
            Pausa();

            Ejercicio5();
            Pausa();

            Ejercicio6();
            Pausa();

            Ejercicio7();
            Pausa();

            Console.WriteLine("Programa terminado. Presiona una tecla para salir...");
            Console.ReadKey();
        }

        // Muestra el grupo e integrantes en la consola
        static void MostrarIntegrantes()
        {
            Console.WriteLine("=== DATOS DEL GRUPO ===");
            Console.WriteLine("Grupo: " + Integrantes.Grupo);

            Console.WriteLine("Integrantes:");
            for (int i = 0; i < Integrantes.Lista.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + Integrantes.Lista[i]);
            }

            Console.WriteLine("========================");
        }

        // Pausa para que se vea cada ejercicio por separado
        static void Pausa()
        {
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Presiona ENTER para continuar...");
            Console.ReadLine();
            Console.WriteLine("----------------------------------------\n");
        }

        // 1. Sintaxis básica y variables
        static void Ejercicio1()
        {
            Console.WriteLine("EJERCICIO 1: Sintaxis básica y variables");

            // Mensaje de bienvenida con el nombre del grupo
            Console.WriteLine("Bienvenidos, somos el " + Integrantes.Grupo);

            // Variables de distintos tipos
            int numeroEntero = 10;
            string texto = "Hola mundo";
            double decimalDoble = 3.1416;
            bool esVerdadero = true;

            // Imprimir variables
            Console.WriteLine("int: " + numeroEntero);
            Console.WriteLine("string: " + texto);
            Console.WriteLine("double: " + decimalDoble);
            Console.WriteLine("bool: " + esVerdadero);
        }

        // 2. Estructuras de control
        static void Ejercicio2()
        {
            Console.WriteLine("EJERCICIO 2: Estructuras de control");

            // Pedir un número e indicar si es par o impar
            int numero;
            while (true)
            {
                Console.Write("Ingresa un número: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out numero))
                    break;

                Console.WriteLine("Entrada inválida. Escribe un número entero.");
            }

            if (numero % 2 == 0)
            {
                Console.WriteLine("El número es par.");
            }
            else
            {
                Console.WriteLine("El número es impar.");
            }

            // Bucle for del 1 al 10
            Console.WriteLine("\nNúmeros del 1 al 10:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
        }

        // 3. Clases y objetos
        static void Ejercicio3()
        {
            Console.WriteLine("EJERCICIO 3: Clases y objetos");

            // Creamos 3 objetos Persona usando los integrantes del grupo
            // (si quieres, ajusta edades reales)
            Persona p1 = new Persona(Integrantes.Lista[0], 20);
        

            // Llamar Presentarse()
            p1.Presentarse();
           
        }

        // 4. Herencia
        static void Ejercicio4()
        {
            Console.WriteLine("EJERCICIO 4: Herencia");

            Animal perro = new Perro();
            Animal gato = new Gato();

            perro.HacerSonido();
            gato.HacerSonido();
        }

        // 5. Polimorfismo
        static void Ejercicio5()
        {
            Console.WriteLine("EJERCICIO 5: Polimorfismo");

            // Lista de animales, pero todos se guardan como Animal
            List<Animal> animales = new List<Animal>();
            animales.Add(new Perro());
            animales.Add(new Gato());

            // Cada objeto responde según su tipo real
            foreach (Animal a in animales)
            {
                a.HacerSonido();
            }
        }

        // 6. Encapsulamiento
        static void Ejercicio6()
        {
            Console.WriteLine("EJERCICIO 6: Encapsulamiento");

            CuentaBancaria cuenta = new CuentaBancaria();

            Console.Write("Ingresa un monto a depositar: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal monto)) return;

            cuenta.Depositar(monto);
            cuenta.ObtenerSaldo();
        }

        // 7. Interfaces y abstracción
        static void Ejercicio7()
        {
            Console.WriteLine("EJERCICIO 7: Interfaces");

            IVehiculo carro = new Carro();
            IVehiculo moto = new Motocicleta();

            Console.WriteLine("\nProbando Carro:");
            carro.Encender();
            carro.Apagar();

            Console.WriteLine("\nProbando Motocicleta:");
            moto.Encender();
            moto.Apagar();
        }
    }
}
