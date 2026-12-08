using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        int a = 7, b = 3;

        // Целочислено частно
        int quotient = a / b;        // 2
        int remainder = a % b;       // 1

        Console.WriteLine("7 / 3 = {0}, остатък {1}", quotient, remainder);

        // Отрицателни числа – закръгляне към нулата
        Console.WriteLine("-7 / 3 = {0}, остатък {1}", -7 / 3, -7 % 3);

        Console.WriteLine("7 / -3 = {0}, остатък {1}", 7 / -3, 7 % -3);

        Console.WriteLine("-7 / -3 = {0}, остатък {1}", -7 / -3, -7 % -3);

        Console.ReadKey();
    }
}
