using System;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            // Task 1
            Dog dog = new Dog();
            Cat cat = new Cat();
            Console.WriteLine("Dog says:");
            dog.MakeSound();
            Console.WriteLine("Cat says:");
            cat.MakeSound();

            // Task 2
            Console.WriteLine("\n--- Shapes ---");
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);
            Console.WriteLine($"Circle: Area = {circle.GetArea():F2}, Perimeter = {circle.GetPerimeter():F2}");
            Console.WriteLine($"Rectangle: Area = {rectangle.GetArea():F2}, Perimeter = {rectangle.GetPerimeter():F2}");

            // Task 3
            Console.WriteLine("\n--- Movable Objects ---");
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();
            car.Move();
            bicycle.Move();

            Console.WriteLine("\nPress Enter to exit...");
            Console.ReadLine();
        }
    }
}
