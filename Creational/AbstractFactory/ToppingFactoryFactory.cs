using System;

namespace AbstractFactory
{
    public class ToppingFactoryFactory
    {
        public static ToppingFactory GetToppingFactory(string type)
        {
            return type.ToLower() switch
            {
                "standard" => new StandardToppingFactory(),
                "mexican" => new MexicanToppingFactory(),
                "turkish" => new TurkishToppingFactory(),
                _ => throw new ArgumentException("No such factory.")
            };
        }
    }
}