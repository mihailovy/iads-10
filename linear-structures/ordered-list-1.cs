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
            //                      0         1      2        3        4
            string[] masiv = {"Boyan", "Stoyan", "Tea", "Peter", "Gosho"};
            int[] podredba = {      3,        2,     4,       0,       1};
            
            // -67 -> 67 -> 89 - > 801 - > 903

            // Печат на всички елементи на масива - O(n)
            for (int i = 0; i < podredba.Length; i++) {
                Console.WriteLine(masiv[ podredba[i] ]);
            }
            Console.ReadLine();
        }
    }
}
