using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1, num2, suma;
            Console.WriteLine("Ingrese el número 1: ");
            num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el número 2: ");
            num2 = double.Parse(Console.ReadLine());

            suma = num1 + num2;

            Console.WriteLine("La suma es: "+suma);
        }
    }
}
