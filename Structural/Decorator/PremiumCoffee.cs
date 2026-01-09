using System.Collections.Generic;
using System.Linq;

namespace Decorator
{
    public abstract class PremiumCoffee : ExtraCoffee
    {
        protected List<IPriceable>? sides;

        public override double GetPrice()
        {
            return base.GetPrice()
                   + sides!.Sum(s => s.GetPrice());
        }
    }
}