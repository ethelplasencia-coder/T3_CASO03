using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaArreglo;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la longitud del arreglo: ");
            int n = int.Parse(Console.ReadLine());

            Arreglo miArreglo = new Arreglo(n);

            int opcion;

            do
            {

                Console.Clear();
                Console.WriteLine("===== MENÚ PRINCIPAL =====");
                Console.WriteLine("[1] Generar elementos aleatorios");
                Console.WriteLine("[2] Mostrar arreglo");
                Console.WriteLine("[3] Buscar un elemento");
                Console.WriteLine("[4] Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                Console.Clear();


                switch (opcion)
                {
                    case 1:

                        miArreglo.GenerarAleatorio();
                        Console.WriteLine("Arreglo generado correctamente.");
                        break;

                    case 2:
                        Console.WriteLine(miArreglo.Mostrar());
                        break;

                    case 3:
                        Console.Write("Ingrese el número a buscar: ");
                        int num = int.Parse(Console.ReadLine());
                        Console.WriteLine(miArreglo.BuscarElemento(num));
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            } while (opcion != 4);
        }
    }
}
