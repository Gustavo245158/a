using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio,preciotot, igv;
            Console.WriteLine("Ingrese el precio de un producto: ");
            precio = double.Parse(Console.ReadLine());
            igv = precio * 0.18;
            preciotot = precio + igv;
            Console.WriteLine("Precio total: " +preciotot);
        }
    }
}
