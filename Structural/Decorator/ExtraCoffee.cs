using System.Collections.Generic;
using System.Linq;

namespace Decorator
{
    public abstract class ExtraCoffee : Coffee
    {
        protected Coffee? _baseCoffee;
        protected List<IPriceable>? extras;

        public override double GetPrice()
        {
            return _baseCoffee!.GetPrice()
                   + extras!.Sum(e => e.GetPrice());
        }
    }
}