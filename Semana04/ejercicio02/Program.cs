using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio02
{
    internal class Program
    {
        static int mayorTres(int a, int b, int c)
        {
            int mayor = a;
            if (b > mayor)
            {
                mayor = b;
            }
            if (c > mayor)
            { 
                mayor = c;            
            }

            return mayor;


        }

        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el primer valor: ");
            int n1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo valor: ");
            int n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el terce valor: ");
            int n3 = int.Parse(Console.ReadLine());

            int r = mayorTres(n1, n2, n3);
            Console.WriteLine("El mayor es: "+r);
            

        }


    }
}
