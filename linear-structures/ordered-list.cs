using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Инициализация
            int[] masiv = { -345,  89, 101, 56, -600009, 801, 903,
                                   67, -67, 89 };

            // Промяна на третия елемент - O(1)
            masiv[2] = 8001;

            // Печат на всички елементи на масива - O(n)
            for (int i = 0; i < masiv.Length; i++) {
                Console.WriteLine(masiv[i]);
            }
            Console.ReadLine();
        }
    }
}
