using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_5
{
    internal class Time
    {
        private int hours;
        private int minutes;
        private int seconds;

        public Time(int hours, int minutes, int seconds) // Конструктор
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
            Normalize();
        }

        public int this[int index]  // Индексатор для доступа к частям времени
        {
            get
            {
                return index switch
                {
                    0 => hours,
                    1 => minutes,
                    2 => seconds,
                    _ => throw new IndexOutOfRangeException("Индекс должен быть 0, 1 или 2.")
                };
            }
            set
            {
                switch (index)
                {
                    case 0:
                        hours = value;
                        break;
                    case 1:
                        minutes = value;
                        break;
                    case 2:
                        seconds = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException("Индекс должен быть 0, 1 или 2.");
                }
                Normalize();
            }
        }

        private void Normalize()// Нормализация времени (приведение к корректному виду)
        {
            if (seconds >= 60)
            {
                minutes += seconds / 60;
                seconds %= 60;
            }
            if (minutes >= 60)
            {
                hours += minutes / 60;
                minutes %= 60;
            }
        }

        public static bool operator >(Time t1, Time t2)  // Перегрузка оператора >
        {
            return t1.ToSeconds() > t2.ToSeconds();
        }

        public static bool operator <(Time t1, Time t2)  // Перегрузка оператора >
        {
            return t1.ToSeconds() < t2.ToSeconds();
        }

        private int ToSeconds() // Преобразование времени в общее количество секунд
        {
            return hours * 3600 + minutes * 60 + seconds;
        }

        public override string ToString()  // Переопределение метода ToString()
        {
            return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
        }
    }
}
