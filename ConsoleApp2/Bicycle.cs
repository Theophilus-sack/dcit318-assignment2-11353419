using System;

namespace ConsoleApp2
{
    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("The bicycle is moving");
        }
    }
}
