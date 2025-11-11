using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var v1 = new Vector(1, 2, 3);
            var v2 = new Vector(4, 5, 6);

            Console.WriteLine(v1 * v2); // 32
            v1[1] = 10; // Изменяем второй элемент вектора v1
            Console.WriteLine(v1); // [1, 10, 3]
        }
    }
}
