using System;

class Program
{
    const int SIZE = 5;

    static int[] queue = new int[SIZE];

    static int front = 0;
    static int rear = 0;
    static int count = 0;

    // Добавяне на елемент
    static void Enqueue(int value)
    {
        if (count == SIZE)
        {
            Console.WriteLine("Опашката е пълна!");
            return;
        }

        queue[rear] = value;
        rear = (rear + 1) % SIZE;
        count++;
    }

    // Изваждане на елемент
    static int Dequeue()
    {
        if (count == 0)
        {
            Console.WriteLine("Опашката е празна!");
            return -1;
        }

        int value = queue[front];
        front = (front + 1) % SIZE;
        count--;

        return value;
    }

    // Преглеждане на първия елемент
    static int Peek()
    {
        if (count == 0)
        {
            Console.WriteLine("Опашката е празна!");
            return -1;
        }

        return queue[front];
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        // Добавяне на 5 елемента
        Enqueue(101);
        Enqueue(202);
        Enqueue(303);
        Enqueue(404);
        Enqueue(505);

        Console.WriteLine("Първи елемент: " + Peek());

        Console.WriteLine("Изваден: " + Dequeue());
        Console.WriteLine("Изваден: " + Dequeue());

        // Благодарение на зациклянето
        // можем да използваме освободените позиции
        Enqueue(606);
        Enqueue(707);

        Console.WriteLine("Първи елемент: " + Peek());
    }
}
