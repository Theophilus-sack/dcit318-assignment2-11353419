using System;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Dog dog = new Dog();
            Cat cat = new Cat();

            Console.WriteLine("Dog says:");
            dog.MakeSound();

            Console.WriteLine("Cat says:");
            cat.MakeSound();

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
