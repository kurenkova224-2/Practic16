using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var t1 = new Time(14, 35, 9);
            var t2 = new Time(12, 45, 30);

            Console.WriteLine(t1); // Вывод: 14:35:09
            Console.WriteLine(t2); // Вывод: 12:45:30

            Console.WriteLine(t1 > t2); // Вывод: True
            Console.WriteLine(t1[0]); // Вывод: 14 (часы)
            Console.WriteLine(t1[1]); // Вывод: 35 (минуты)
            Console.WriteLine(t1[2]); // Вывод: 9 (секунды)

            t1[2] = 45; // Устанавливаем секунды
            Console.WriteLine(t1); // Вывод: 14:35:45
        }
    }
}
