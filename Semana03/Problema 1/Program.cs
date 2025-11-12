using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione un cargo");
            Console.WriteLine("1. Gerente");
            Console.WriteLine("2. Asistente");
            Console.WriteLine("3. Administrador");
            Console.WriteLine("4. Supervisor");
            Console.WriteLine("5. Operario");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Su sueldo es 7500");
            break;
                case 2:
                    Console.WriteLine("Su sueldo es 6000");
                    break;
                case 3:
                    Console.WriteLine("Su sueldo es 4200");
                    break;
                case 4:
                    Console.WriteLine("Su sueldo es 3000");
                    break;
                case 5:
                    Console.WriteLine("Su sueldo es 2500");
                    break;
            }
        }
    }
}
