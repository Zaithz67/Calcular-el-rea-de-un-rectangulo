using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calcular_el_área_de_un_rectangulo
{
    class Program
    {
        static void Main(string[] args)
        {
            int b, h, a;
            Console.WriteLine("Escribe la base del rectángulo");
            b = int.Parse(Console.ReadLine());
            Console.WriteLine("Escribe la altura del rectangulo");
            h = int.Parse(Console.ReadLine());
            a = b * h;
            Console.WriteLine("El area del rectángulo es " + a);

        }
    }
}
