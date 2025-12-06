//A deque is like a line where you can insert/ remove from both ends

//The key Concepts: Doubly linked list logic used here. You can remove from front or rear- very flexible - 
//Backend analogy: managing server job queues, or browser ,cache eviction
//I DONT UNDERSTAND THIS YET YOU WILL EXPLAINS (Now i have to understand this now and not later)
using System;

class DequeNode
{
    public int Data;
    public DequeNode Next;
    public DequeNode Prev;

    public DequeNode(int data)
    {
        Data = data;
    }
}

class Deque
{
    private DequeNode head; //private field pointing at the front of the deque. if head == null deque is empty
    private DequeNode tail; //private field pointing at the rear of the dequ. if tail == null deque is empty
    //head and tail allow O(1) inserts/removals at both ends

    public void AddFront(int data)
    {
        DequeNode newNode = new DequeNode(data); //This is just an initialization to hold more new data
        if (head == null) //if head are null 
            head = tail = newNode; //seo therefore, the haead and tail are newNode
        else
        {
            newNode.Next = head; 
            head.Prev = newNode;
            head = newNode; 
            //This operation is 0(1).
        }
    }

    public void AddRear(int data)
    {
        DequeNode newNode = new DequeNode(data);
        if (tail == null)
            head = tail = newNode;
        else
        {
            tail.Next = newNode;
            newNode.Prev = tail;
            tail = newNode;
        }
    }

    public int RemoveFront()
    {
        if (head == null)
            throw new InvalidOperationException("Deque is empty!");

        int value = head.Data; //This is to save the node we want to remove
        head = head.Next;
        if (head != null) head.Prev = null; //if there is now head, reset prev to null becaise it is in the front
        else tail = null;
        return value;
    }

    public int RemoveRear()
    {
        if (tail == null)
            throw new InvalidOperationException("Deque is empty!");

        int value = tail.Data;
        tail = tail.Prev;
        if (tail != null) tail.Next = null;
        else head = null;
        return value;
    }

    public void Print()
    {
        Console.Write("Deque (front → rear): ");
        var current = head; //start traversal at the head
        while (current != null) //iterate until end of deque
        {
            Console.Write(current.Data + " ");
            current = current.Next; //Print each value and a space
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        var dq = new Deque();
        dq.AddRear(10);
        dq.AddRear(20);
        dq.AddFront(5);
        dq.Print();

        Console.WriteLine($"Removed from front: {dq.RemoveFront()}");
        Console.WriteLine($"Removed from rear: {dq.RemoveRear()}");
        dq.Print();
    }
}