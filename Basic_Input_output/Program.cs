using System;

class Program
{
    static void Main()
    {
        // Declare variables
        string name, address;
        int age;

        // Take input from user
        Console.Write("Enter your name: ");
        name = Console.ReadLine();

        Console.Write("Enter your age: ");
        age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your address: ");
        address = Console.ReadLine();

        // Display formatted output
        Console.WriteLine("\n--- User Information ---");
        Console.WriteLine("Name    : " + name);
        Console.WriteLine("Age     : " + age);
        Console.WriteLine("Address : " + address);

        Console.ReadLine();
    }
}
