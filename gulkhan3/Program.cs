using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Square(int x)
            {
                return x * x;
            }

            Console.Write("Введите число: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine(Square(n));

        }
    }
}
