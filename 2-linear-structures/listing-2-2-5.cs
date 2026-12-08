
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        // Инициализация на динамичен списък
        List<int> list = new List<int> { 101, 202, 311, 410, 567 };

        // Промяна на втория елемент (индекс 1)
        list[1] = 999;

        // Добавяме шестия елемент (списъкът се разширява автоматично)
        list.Add(600);

        // Извеждаме резултата
        Console.WriteLine("Елементите на списъка:");

        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i] + " ");
        }

        Console.ReadKey();
    }
}
