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
            double numero;
            Console.WriteLine("Ingrese un número: ");
            //umero = Convert.ToDouble(Console.ReadLine());
            numero = double.Parse(Console.ReadLine());
            if (numero > 0)
            {
                Console.WriteLine("El número es positivo");
            }
            else if(numero < 0)

            {
                Console.WriteLine("El número es negativo");
            }
            else
            {
                Console.WriteLine("El número es cero");
            }
        }
    }
}
