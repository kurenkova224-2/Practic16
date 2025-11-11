using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_3
{
    internal class Money
    {
        private int rubles; // Рубли
        private int kopecks; // Копейки

        public Money(int rubles, int kopecks)
        {
            this.rubles = rubles + kopecks / 100; // Перенос копеек в рубли
            this.kopecks = kopecks % 100; // Остаток копеек
        }

        public static Money operator +(Money m1, Money m2)         // Перегрузка оператора сложения
        {
            return new Money(m1.rubles + m2.rubles, m1.kopecks + m2.kopecks);
        }

        public static Money operator -(Money m1, Money m2)   // Перегрузка оператора вычитания
        {
            int totalKopecks1 = m1.rubles * 100 + m1.kopecks;
            int totalKopecks2 = m2.rubles * 100 + m2.kopecks;
            int resultKopecks = totalKopecks1 - totalKopecks2;

            if (resultKopecks < 0)
            {
                throw new InvalidOperationException("Результат не может быть отрицательным");
            }

            return new Money(0, resultKopecks);
        }

        public static bool operator ==(Money m1, Money m2)         // Перегрузка оператора равенства
        {
            return (m1.rubles == m2.rubles) && (m1.kopecks == m2.kopecks);
        }

        public static bool operator !=(Money m1, Money m2)       // Перегрузка оператора неравенства
        {
            return !(m1 == m2);
        }

        public override string ToString()  // Переопределение метода ToString()
        {
            return $"{rubles} руб {kopecks} коп";
        }

        public override bool Equals(object obj)  // Переопределение методов Equals и GetHashCode для корректной работы с == и !=
        {
            if (obj is Money other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return rubles.GetHashCode() ^ kopecks.GetHashCode();
        }
    }
}
