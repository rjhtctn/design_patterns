using System;
using System.Collections.Generic;

namespace AbstractFactory
{
    public class PepperoniPizza : Pizza
    {
        public PepperoniPizza(List<IIngredient> extraIngredients) : base(extraIngredients) { }
        public PepperoniPizza() { }
        public override void Bake()
        {
            extraIngredients?.ForEach(i => Console.WriteLine(i.Name()));
            Console.WriteLine("I am a pepperoni pizza");
        }
    }
}