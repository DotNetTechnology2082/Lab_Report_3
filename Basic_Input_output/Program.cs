using System;

namespace LabReport3
{
    class Program
    {
        static void Main(string[] args)
        {
            // Title of the Program
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("     User Information Input System        ");
            Console.WriteLine("------------------------------------------\n");

            // Taking Inputs from the User
            Console.Write("Enter your Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your Age: ");
            // Error handling for age input
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid age. Setting age to 0.");
                age = 0;
            }

            Console.Write("Enter your Address: ");
            string address = Console.ReadLine();

            // Displaying the information in a formatted structure
            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine("            FORMATTED REPORT              ");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"| {"NAME",-10} | {name,-25} |");
            Console.WriteLine($"| {"AGE",-10} | {age,-25} |");
            Console.WriteLine($"| {"ADDRESS",-10} | {address,-25} |");
            Console.WriteLine("------------------------------------------");

            // Keep the console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}