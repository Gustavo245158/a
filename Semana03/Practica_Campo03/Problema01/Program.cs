using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la edad: ");
            int edad = int.Parse(Console.ReadLine());

            if (edad < 0)
            {
                Console.WriteLine("La edad no puede ser negativa.");
            }
            else if (edad <= 10)
            {
                Console.WriteLine("Niño");
            }
            else if (edad <= 18)
            {
                Console.WriteLine("Adolescente");
            }
            else if (edad <= 50)
            {
                Console.WriteLine("Adulto");
            }
            else
            {
                Console.WriteLine("Adulto mayor");
            }
        }
    }
}

