namespace Bridge
{
    public class Car : Vehicle
    {
        public Car(ISteeringWheel steeringWheel)
        {
            this.steeringWheel = steeringWheel;
        }

        public override void Move(int direction, int speed)
        {
            if (steeringWheel != null)
            {
                steeringWheel.SetDirection(direction);
            }
        }
    }
}