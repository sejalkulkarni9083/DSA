using MenuDrivenNode.Models;

namespace MenuDrivenNode.Services;

public class LinkedList
{
    Node head = null;

    public void Add(int data)
    {
        Node newNode = new Node(data);

        if (head == null)
        {
            head = newNode;
            return;
        }

        Node Current = head;
        while (Current.Next != null)
        {
            Current = Current.Next;
        }
        Current.Next = newNode;
        

    }


    public void Display()
    {
        if (head == null)
        {
            Console.WriteLine("Emplty LinkedList");
            return;
        }

        Node Current = head;

        while (Current != null)
        {
            Console.WriteLine(Current.Data);
            Current = Current.Next;
           
        }
    }


     public void Update(int oldValue,int newValue)
        {
            if(head==null)
            {
                Console.WriteLine("Empty");
                return;
            }

            Node Current=head;

            while(Current!=null)
            {
                if(Current.Data==oldValue)
                {
                    Current.Data=newValue;

                    Console.WriteLine("Updated");

                    return;
                }

                Current=Current.Next;
            }

            Console.WriteLine("Node Not Found");
        }

    
    public void Remove(int value)
        {
            if(head==null)
            {
                Console.WriteLine("Empty");
                return;
            }

            if(head.Data==value)
            {
                head=head.Next;
                Console.WriteLine("Deleted");
                return;
            }

            Node Current=head;

            while(Current.Next!=null)
            {
                if(Current.Next.Data==value)
                {
                    Current.Next=Current.Next.Next;

                    Console.WriteLine("Deleted");

                    return;
                }

                Current=Current.Next;
            }

            Console.WriteLine("Node Not Found");
        }
}