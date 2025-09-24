using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GematriaCalculator
{
    public static class HebrewGematria
    {
        private static readonly Dictionary<char, int> _dictionary = new Dictionary<char, int>
        {
            {'A',1 },
            {'B',2 },
            {'C',3 },
            {'G',3 },
            {'D',4 },
            {'E',5 },
            {'F',6 },
            {'U',6 },
            {'V',6 },
            {'W',6 },
            {'Y',6 },
            {'Z',7 },
            {'H',8 },
            {'J',10 },
            {'I',10 },
            {'K',20 },
            {'L',30 },
            {'M',40 },
            {'N',50 },
            {'X',60 },
            {'O',70 },
            {'P',80 },
            {'Q',100 },
            {'R',200 },
            {'S',300 },
            {'T',400 }
        };

        //finished, tested
        private static Dictionary<char, int> Dictionary
        {
            get
            {
                return _dictionary;
            }
        }

        //finished, tested
        public static int Calculate(string input)
        {
            if (input == null) throw new ArgumentNullException();
            if (input == "") return 0;
            int sum = 0;
            foreach (char c in input)
            {
                char upper = Convert.ToChar(c.ToString().ToUpper());
                int value;
                bool succeeded = Dictionary.TryGetValue(upper, out value);
                if (!succeeded) throw new ArgumentException();
                sum += value;
            }
            return sum;
        }
    }
}
