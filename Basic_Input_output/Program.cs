using System;

class Program
{
    static void Main(string[] args)
    {
        // Taking input from user
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your address: ");
        string address = Console.ReadLine();

        // Displaying formatted output
        Console.WriteLine("\n===== USER INFORMATION =====");
        Console.WriteLine("Name    : " + name);
        Console.WriteLine("Age     : " + age);
        Console.WriteLine("Address : " + address);
        Console.WriteLine("============================");

        Console.ReadKey();
    }
}