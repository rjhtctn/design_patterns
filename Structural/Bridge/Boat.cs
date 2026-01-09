namespace Bridge
{
    public class Boat : Vehicle
    {
        public Boat(ISteeringWheel steeringWheel)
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