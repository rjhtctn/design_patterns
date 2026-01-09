namespace Decorator
{
    public abstract class Coffee : IPriceable
    {
        public abstract string GetName();
        public abstract double GetPrice();
    }
}