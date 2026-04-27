using System;

public class MethodsDemo
{
    public int AddNumbers(int a, int b)
    {
        return a + b;
    }
    public bool IsEven(int number)
    {
        return number % 2 == 0;
    }
    public void PrintMessage()
    {
        Console.WriteLine("Welcome to C# Programming!");
    }
    public void DisplayStudent(string name, int marks)
    {
        Console.WriteLine($"Student Name: {name}, Marks: {marks}");
    }
    public int Multiply(int a, int b)
    {
        return a * b;
    }
    public double Multiply(double a, double b)
    {
        return a * b;
    }
}

public class Method_Tasks
{
    public static void Main(string[] args)
    {
        MethodsDemo obj = new MethodsDemo();
        Console.WriteLine("Sum: " + obj.AddNumbers(10, 20));

        Console.WriteLine("Is 10 Even? " + obj.IsEven(10));

        obj.PrintMessage();

        obj.DisplayStudent("Sindhu", 95);

        Console.WriteLine("Multiply int: " + obj.Multiply(5, 3));
        Console.WriteLine("Multiply double: " + obj.Multiply(2.5, 4.0));
    }
}