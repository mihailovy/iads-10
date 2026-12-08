using System;

class Program
{
    static int[] stack = new int[5];
    static int top = -1;

    // Добавяне на елемент в стека
    static void Push(int value)
    {
        if (top + 1 >= stack.Length)
        {
            Console.WriteLine("Stack overflow");
        } else {
            top++;
            stack[top] = value;
        }       
    }

    // Изваждане на елемент от стека
    static int Pop()
    {
        if (top == -1)
        {
            Console.WriteLine("Стекът е празен!");
            return -1;
        }

        int value = stack[top];
        top--;

        return value;
    }

    // Преглеждане на последния елемент
    static int Peek()
    {
        if (top == -1)
        {
            Console.WriteLine("Стекът е празен!");
            return -1;
        }

        return stack[top];
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
    // Добавяне на 5 елемента
        Push(101);
        Push(505);
        Push(403);
        Push(-67);
        Push(108);
        Push(2000);

        Console.WriteLine("Последен елемент: " + Peek());

        Console.WriteLine("Изваден: " + Pop());
        Console.WriteLine("Изваден: " + Pop());

        Console.WriteLine("Последен елемент: " + Peek());
    }
}

