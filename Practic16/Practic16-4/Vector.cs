using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_4
{
    internal class Vector
    {
        private double[] elements;

    
        public Vector(params double[] values)  // Конструктор, принимающий массив значений
        {
            elements = new double[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                elements[i] = values[i];
            }
        }

        public double this[int index]  // Индексатор для доступа к элементам вектора
        {
            get => elements[index];
            set => elements[index] = value;
        }

        public static double operator *(Vector v1, Vector v2) // Перегрузка оператора скалярного произведения
        {
            if (v1.elements.Length != v2.elements.Length)
            {
                throw new ArgumentException("Векторы должны быть одной длины для скалярного произведения.");
            }

            double result = 0;
            for (int i = 0; i < v1.elements.Length; i++)
            {
                result += v1.elements[i] * v2.elements[i];
            }
            return result;
        }

        public override string ToString() // Переопределение метода ToString()
        {
            return "[" + string.Join(", ", elements) + "]";
        }
    }
}
