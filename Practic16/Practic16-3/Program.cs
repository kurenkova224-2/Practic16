using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ml = new Money(10, 50);
            var m2 = new Money(5, 75);

            Console.WriteLine(ml + m2); // 16 рублей 25 копейки
            Console.WriteLine(ml == new Money(10, 50)); // True
            Console.WriteLine(ml != m2); // True
        }
    }
}
