namespace Bridge
{
    public abstract class Vehicle
    {
        protected ISteeringWheel? steeringWheel;

        public abstract void Move(int direction, int speed);
    }
}