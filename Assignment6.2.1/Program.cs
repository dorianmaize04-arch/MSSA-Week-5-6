/* 1. Write a C# program to implement a stack by using array with push and pop operations. */
using System;

class Program
{
    static void Main(string[] args)
    {
        MyStack stack = new MyStack(5);

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        stack.Display();

        Console.WriteLine($"Popped: {stack.Pop()}");

        stack.Push(40);

        stack.Display();

        Console.WriteLine($"Popped: {stack.Pop()}");
        Console.WriteLine($"Popped: {stack.Pop()}");

        stack.Display();
    }
}

class MyStack
{
    private int[] stack;
    private int top;

    public MyStack(int size)
    {
        stack = new int[size];
        top = -1;
    }

    public void Push(int value)
    {
        if (top == stack.Length - 1)
        {
            Console.WriteLine("Stack is full.");
            return;
        }

        top++;
        stack[top] = value;
    }

    public int Pop()
    {
        if (top == -1)
        {
            Console.WriteLine("Stack is empty.");
            return -1;
        }

        int value = stack[top];
        top--;

        return value;
    }

    public void Display()
    {
        Console.WriteLine("Stack contents:");

        for (int i = top; i >= 0; i--)
        {
            Console.WriteLine(stack[i]);
        }
    }
}