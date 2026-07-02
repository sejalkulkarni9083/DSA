using System;

public class Node
{
    public int Data;
    public Node Next;
}

public class Program
{
    static void Main()
    {


        Node n1 = new Node();
        n1.Data = 20;

        Node n2 = new Node();
        n2.Data = 30;

        Node n3 = new Node();
        n3.Data = 40;

        n1.Next = n2;
        n2.Next = n3;
        Node Current = n1;
        
        

        while (Current != null)
        {
            Console.WriteLine(Current.Data);
            Current = Current.Next;
        }

        

    }
}