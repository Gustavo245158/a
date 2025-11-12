using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double anio;
            Console.WriteLine("Introduce un año: ");
            anio = double.Parse(Console.ReadLine());
            if (anio % 4 == 0)
            {
                Console.WriteLine("El año es bisiesto");
            }
            else
            {
                Console.WriteLine("El año no es bisiesto");
            }


        }
    }
}
