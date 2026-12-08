using System;

namespace OrderedListExample
{
    class Node
    {
        public string myData;
        public Node next;
    }
    
    class Program
    {
        static void Main()
        {
            // "Boyan" -> "Stoyan" -> Alexander" -> "Simeon"
            Node ob1 = new Node();
            ob1.myData = "Boyan";
            
            Node ob2 = new Node();
            ob2.myData = "Stoyan";
            
            Node ob3 = new Node();
            ob3.myData = "Alexander";
            
            Node ob4 = new Node();
            ob4.myData = "Simeon";
            
            // Linking the objects into an ordered list
            Node listHead = ob1;
            ob1.next = ob2;
            ob2.next = ob3;
            ob3.next = ob4;
            ob4.next = null;

        }
    }
}
