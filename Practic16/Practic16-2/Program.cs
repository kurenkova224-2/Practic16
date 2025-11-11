using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var s = new Score();
            s["Математика"] = 5;
            s["Русский"] = 4;

            Console.WriteLine(s["Математика"]); // 5
            Console.WriteLine(s); // Математика: 5, Русский: 4, Физика: 0
        }
    }
}
