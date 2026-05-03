using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Решение линейного уравнения 0=kx+b");
            Console.Write("Введите коэффициент k = ");
            double k = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите коэффициент b = ");
            double b = Convert.ToDouble(Console.ReadLine());

            Function function = new Function(k, b);

            Console.WriteLine(function.Root());
            Console.ReadKey();
        }
    }
}
