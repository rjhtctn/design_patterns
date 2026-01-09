namespace Bridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BridgeDemo();
        }

        public static void BridgeDemo()
        {
            Vehicle car = new Car(new CarSteeringWheel());
            car.Move(20, 30);

            Vehicle boat = new Boat(new BoatSteeringWheel());
            boat.Move(100, 200);
        }
    }
}