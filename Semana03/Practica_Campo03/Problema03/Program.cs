using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Altura de la pirámide (N): ");
            int N = int.Parse(Console.ReadLine());

            for (int fila = 1; fila <= N; fila++)
            {
                for (int e = 0; e < N - fila; e++)
                    Console.Write(" ");

                for (int ast = 0; ast < 2 * fila - 1; ast++)
                    Console.Write("*");

                Console.WriteLine();
            }

        }
    }
}
