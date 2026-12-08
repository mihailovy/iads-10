using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Създаваме свързан списък от цели числа
        LinkedList<int> numbers = new LinkedList<int>();
        // Добавяме елементи
        numbers.AddLast(10);
        numbers.AddLast(20);
        numbers.AddLast(30);
        // Добавяме елемент в началото
        numbers.AddFirst(5);
        // Извеждаме всички елементи
        Console.WriteLine("The linked list is:");
        foreach (int number in numbers) {
            Console.WriteLine(number);
        }
        // Премахваме елемент
        numbers.Remove(20);
        Console.WriteLine("We remove 20:");
        foreach (int number in numbers) {
            Console.WriteLine(number);
        }
    }
}

