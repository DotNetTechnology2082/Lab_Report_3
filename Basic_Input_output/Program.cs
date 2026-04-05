using System;

class Program
{
    static void Main()
    {
        string name;
        int age;

        Console.Write("Enter your name: ");
        name = Console.ReadLine();

        Console.Write("Enter your age: ");
        age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\n--- Formatted Output ---");
        Console.WriteLine("Name: {0}", name);
        Console.WriteLine("Age: {0}", age);

        Console.ReadLine();
    }
}