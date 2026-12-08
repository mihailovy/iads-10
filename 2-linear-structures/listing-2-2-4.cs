
using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        int[] arr = { 101, 202, 311, 410, 567 };

        // Промяна на втория елемент
        arr[1] = 999;

        // Създаваме нов масив с 6 елемента
        int[] newArr = new int[6];

        // Копираме стария масив
        for (int i = 0; i < arr.Length; i++)
        {
            newArr[i] = arr[i];
        }

        // Добавяме шестия елемент
        newArr[5] = 600;

        // Извеждаме резултата
        Console.WriteLine("Елементите на новия масив:");

        for (int i = 0; i < newArr.Length; i++)
        {
            Console.Write(newArr[i] + " ");
        }

        Console.ReadKey();
    }
}
