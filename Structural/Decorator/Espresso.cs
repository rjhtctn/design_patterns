namespace Decorator
{
    public class Espresso : Coffee
    {
        public override string GetName()
        {
            return "Espresso";
        }

        public override double GetPrice()
        {
            return 100.0;
        }
    }
}