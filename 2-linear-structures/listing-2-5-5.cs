
using System;

class Program
{
    // Клас за възел на свързания списък
    class Node
    {
        public int Value;
        public Node Next;

        public Node(int value)
        {
            Value = value;
            Next = null;
        }
    }

    // Клас Стек
    class MyStack
    {
        private Node top;

        // Добавяне на елемент в стека
        public void Push(int value)
        {
            Node newNode = new Node(value);

            newNode.Next = top;
            top = newNode;
        }

        // Изваждане на елемент от стека
        public int? Pop()
        {
            if (top == null)
            {
                Console.WriteLine("Стекът е празен!");
                return null;
            }

            int value = top.Value;
            top = top.Next;

            return value;
        }

        // Преглеждане на последния елемент
        public int? Peek()
        {
            if (top == null)
            {
                Console.WriteLine("Стекът е празен!");
                return null;
            }

            return top.Value;
        }
    }

    // Главна програма
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        MyStack stack = new MyStack();

        stack.Push(101);
        stack.Push(505);
        stack.Push(403);
        stack.Push(-67);
        stack.Push(108);

        Console.WriteLine("Последен елемент: " + stack.Peek());

        Console.WriteLine("Изваден: " + stack.Pop());
        Console.WriteLine("Изваден: " + stack.Pop());

        Console.WriteLine("Последен елемент: " + stack.Peek());
    }
}
