using System;

namespace Bridge
{
    public class CarSteeringWheel : ISteeringWheel
    {
        public void SetDirection(int direction)
        {
            Console.WriteLine("Car direction set to: " + direction);
        }
    }
}