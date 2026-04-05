using System;

class Program
{
    static void Main(string[] args)
    {
        // Taking user input
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your address: ");
        string address = Console.ReadLine();

        // Displaying formatted output
        Console.WriteLine("\n----- User Information -----");
        Console.WriteLine($"Name    : {name}");
        Console.WriteLine($"Age     : {age}");
        Console.WriteLine($"Address : {address}");
        Console.WriteLine("----------------------------");

        // Keep console open
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
