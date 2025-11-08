using System;

namespace ExamenFinal_IVSerie
{
    class Program
    {
        // Función recursiva para calcular el número de Fibonacci
        static int Fibonacci(int n)
        {
            if (n <= 1)
                return n;
            else
                return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        static void Main(string[] args)
        {
            int opcion;
            char continuar;

            do
            {
                Console.Clear();
                Console.WriteLine("Examen Final - 008 Algoritmos");
                Console.WriteLine("UMG 2025\n");
                Console.WriteLine("Bienvenido al sistema. Seleccione una opción:\n");
                Console.WriteLine("1. Mostrar Nombre Completo");
                Console.WriteLine("2. Mostrar Carné");
                Console.WriteLine("3. Mostrar DPI");
                Console.WriteLine("4. Mostrar Fecha de Nacimiento");
                Console.WriteLine("5. Calcular Serie de Fibonacci");
                Console.WriteLine("6. Salir");
                Console.Write("\nOpción: ");

                // Validar que la opción sea un número entero
                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Write("Error. Ingrese un número válido: ");
                }

                Console.Clear();
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Nombre Completo: **Grisel Alejandra Morales Pérez**");
                        break;

                    case 2:
                        Console.WriteLine("Carné: **1790-25-13475**");
                        break;

                    case 3:
                        Console.WriteLine("DPI: **2981 55125 0611**");
                        break;

                    case 4:
                        Console.WriteLine("Fecha de Nacimiento: **22 de Agosto de 2007**");
                        break;

                    case 5:
                        Console.Write("Ingrese un número entero positivo: ");
                        int num;
                        while (!int.TryParse(Console.ReadLine(), out num) || num <= 0)
                        {
                            Console.Write("Error. Ingrese un número entero positivo: ");
                        }

                        Console.WriteLine($"\nLa serie de Fibonacci hasta el número {num} es:");
                        for (int i = 0; i < num; i++)
                        {
                            Console.Write(Fibonacci(i) + " ");
                        }
                        Console.WriteLine();
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        return;

                    default:
                        Console.WriteLine("Opción inválida, intente nuevamente.");
                        break;
                }

                Console.Write("\n¿Desea realizar otra operación? (S/N): ");
                continuar = Char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine();

            } while (continuar == 'S');

            Console.WriteLine("\nGracias por usar el sistema. ¡Hasta luego!");
        }
    }
}

