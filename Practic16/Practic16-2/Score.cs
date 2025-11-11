using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic16_2
{
    internal class Score
    {
        private Dictionary<string, int> _scores;

        public Score()
        {
            _scores = new Dictionary<string, int>
        {
            { "Математика", 0 },
            { "Русский", 0 },
            { "Физика", 0 }
        };
        }

        public int this[string subject]  // Индексатор для проверки оценок 
        {
            get
            {
                if (_scores.ContainsKey(subject))
                {
                    return _scores[subject];
                }
                throw new ArgumentException("Предмет не найден");
            }
            set
            {
                if (_scores.ContainsKey(subject))
                {
                    _scores[subject] = value;
                }
                else
                {
                    throw new ArgumentException("Предмет не найден");
                }
            }
        }


        public override string ToString()  // Переопределение метода ToString()
        {
            var result = new List<string>();
            foreach (var score in _scores)
            {
                result.Add($"{score.Key}: {score.Value}");
            }
            return string.Join(", ", result);
        }
    }
}
