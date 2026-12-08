using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Queue<int> q = new Queue<int>();

        q.Enqueue(10);
        q.Enqueue(20);
        q.Enqueue(30);
        q.Enqueue(40);

        Console.WriteLine("Елементите в опашката:");

        foreach (int element in q)
        {
            Console.WriteLine(element);
        }

        int deq = q.Dequeue();

        Console.WriteLine("\nПремахнат елемент: " + deq);

        Console.WriteLine("Първи елемент: " + q.Peek());

        Console.WriteLine("Брой елементи: " + q.Count);
    }
}
