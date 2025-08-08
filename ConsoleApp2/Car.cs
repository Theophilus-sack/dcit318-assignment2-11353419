using System;

namespace ConsoleApp2
{
    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("The car is moving");
        }
    }
}
