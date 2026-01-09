using System.Collections.Generic;

namespace Decorator
{
    public class ColombianCoffee : PremiumCoffee
    {
        public ColombianCoffee()
        {
            _baseCoffee = new Latte();
            extras = new List<IPriceable> { new PriceItem(1.25), new PriceItem(0.75) };
            sides = new List<IPriceable> { new PriceItem(2.25), new PriceItem(0.25), new PriceItem(1.50) };
        }

        public override string GetName() => "Colombian";
    }
}