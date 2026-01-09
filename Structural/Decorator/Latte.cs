using System.Collections.Generic;

namespace Decorator
{
    public class Latte : ExtraCoffee
    {
        public Latte()
        {
            _baseCoffee = new Espresso();
            extras = new List<IPriceable> { new PriceItem(30.0), new PriceItem(15.0) };
        }
        public override string GetName() => "Latte";
    }
}