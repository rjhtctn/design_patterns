namespace Decorator
{
    public class PriceItem : IPriceable
    {
        private readonly double _price;
        public PriceItem(double price) => _price = price;
        public double GetPrice() => _price;
    }
}