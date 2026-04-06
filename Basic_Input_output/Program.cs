using System;

class Program
{
    static void Main()
    {
        // Input section
        Console.Write("please enter your name: ");
        string name = Console.ReadLine();

        Console.Write("please mention your age: ");
        int age;
        while (!int.TryParse(Console.ReadLine(), out age))
        {
            Console.Write("Please enter a valid age: ");
        }

        Console.Write("enter your address: ");
        string address = Console.ReadLine();

        // Display section
    
        Console.WriteLine($"Name    : {name}");
        Console.WriteLine($"Age     : {age}");
        Console.WriteLine($"Address : {address}");
        
        
        Console.ReadKey();
    }
}