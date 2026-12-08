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
            //                      0         1      2        3        4          5
            string[] masiv = {"Boyan", "Stoyan", "Tea", "Peter", "Gosho", "Dragomir"};
            int[] podredba = { 5, 4, 3, 1, 0, 2};
            
            // Gosho -> Peter -> Stoyan -> Boyan -> Tea

            // Печат на всички елементи на масива - O(n)
            for (int i = 0; i < podredba.Length; i++) {
                Console.WriteLine(masiv[ podredba[i] ]);
            }
            Console.ReadLine();
        }
    }
}
