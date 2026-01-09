using System;

namespace Bridge
{
    public class BoatSteeringWheel : ISteeringWheel
    {
        public void SetDirection(int direction)
        {
            Console.WriteLine("Boat direction set to " + direction * 10);
        }
    }
}