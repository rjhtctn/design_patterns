using System;
using System.Collections.Generic;

namespace AbstractFactory
{
    public class CheesePizza : Pizza
    {
        public CheesePizza(List<IIngredient> extraIngredients) : base(extraIngredients) { }

        public CheesePizza() { }

        public override void Bake()
        {
            extraIngredients?.ForEach(i => Console.WriteLine(i.Name()));
            Console.WriteLine("I am a cheese pizza");
        }
    }
}