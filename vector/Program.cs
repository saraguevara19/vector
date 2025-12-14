using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("¿De qué tamaño quieres el vector? ");
            int n = int.Parse(Console.ReadLine());   // tamaño elegido en ejecución

            int[] v = new int[n];                   

            // Leer los elementos del vector
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Elemento {i + 1}: ");
                v[i] = int.Parse(Console.ReadLine());
            }

            // Mostrar el vector
            Console.Write("Vector generado: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(v[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Pulsa una tecla para salir...");
            Console.ReadKey();
        }
    }
}
