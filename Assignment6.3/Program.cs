/*  You are developing a program to manage a call queue of customers using the Queue  in C#. The program creates a queue of callers and demonstrates the functionality of enqueueing elements into the queue and iterating over the elements and dequeuing.

Use linked lists. */

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        CallQueue queue = new CallQueue();

        queue.Enqueue("Dorian");
        queue.Enqueue("Michael");
        queue.Enqueue("James");

        queue.Display();

        Console.WriteLine($"\nServing customer: {queue.Dequeue()}");

        queue.Display();

        Console.Write("\nEnter the name of a new caller: ");
        string name = Console.ReadLine() ?? "";

        queue.Enqueue(name);

        queue.Display();

        Console.WriteLine($"\nServing customer: {queue.Dequeue()}");

        queue.Display();
    }
}

class CallQueue
{
    private LinkedList<string> callers = new LinkedList<string>();

    public void Enqueue(string name)
    {
        callers.AddLast(name);
    }

    public string Dequeue()
    {
        if (callers.Count == 0)
        {
            return "No callers waiting.";
        }

        string caller = callers.First!.Value;

        callers.RemoveFirst();

        return caller;
    }

    public void Display()
    {
        Console.WriteLine("\nCustomers waiting in queue:");

        foreach (string caller in callers)
        {
            Console.WriteLine(caller);
        }
    }
}