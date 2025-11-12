using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el valor de n: ");
            int n = int.Parse(Console.ReadLine());
            int suma = 0;
            int i = 1;
            while (i <= n)
            {
                suma = suma + i;
                i++;
            }
            Console.WriteLine("La suma es: "+suma);

        }
    }
}
