using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double bas, altura, area, perimetro;

            Console.WriteLine("Ingrese la base del rectangulo: ");
            bas = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura: ");
            altura = double.Parse(Console.ReadLine());

            area = bas * altura;
            perimetro = 2 * (bas + altura);

            Console.WriteLine("Área: "+area);
            Console.WriteLine("Perimetro: "+perimetro);
        }
    }
}
