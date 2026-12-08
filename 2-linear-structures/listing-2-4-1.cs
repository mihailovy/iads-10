
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // Създаване на стек от цели числа
        Stack<int> s = new Stack<int>();

        // Добавяне на елементи в стека
        s.Push(10);
        s.Push(20);
        s.Push(30);
        s.Push(40);

        Console.WriteLine("Елементите в стека:");

        // Извеждане на всички елементи
        foreach (int element in s)
        {
            Console.WriteLine(element);
        }

        // Премахване на последния добавен елемент
        int pop = s.Pop();

        Console.WriteLine("\nПремахнат елемент: " + pop);

        // Показване на горния елемент без премахване
        Console.WriteLine("Горен елемент: " + s.Peek());

        // Брой на елементите
        Console.WriteLine("Брой елементи: " + s.Count);
    }
}
