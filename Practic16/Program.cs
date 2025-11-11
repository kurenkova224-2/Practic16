using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p1 = new Point(1, 2);
            var p2 = new Point(3, 4);

            Console.WriteLine(p1 + p2); // (1, 2)
            Console.WriteLine(p2 - p1); // (3, 4)
        }
    }
}
