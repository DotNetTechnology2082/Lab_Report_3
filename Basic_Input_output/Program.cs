/*
 * Create a program that takes user name, age, and address as input
Displays the information in a formatted structure
 */
using System;

class Program
{
    public static void Main(string[] args) {
        Console.Write("Enter your username: ");
        string username = Console.ReadLine();

        Console.Write("Enter you age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter your address: ");
        string address = Console.ReadLine();

        Console.WriteLine("-------USER INFORMATION----------");
        Console.WriteLine("Username: " + username);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Address: " + address);
        Console.WriteLine("---------------------------------");
    }
}