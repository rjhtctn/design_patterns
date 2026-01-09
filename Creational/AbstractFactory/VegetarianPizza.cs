using System;
using System.Collections.Generic;

namespace AbstractFactory
{
    public class VegetarianPizza : Pizza
    {
        public VegetarianPizza(){}

        public VegetarianPizza(List<IIngredient> extraIngredients) : base(extraIngredients){}

        public override void Bake()
        {
            extraIngredients?.ForEach(i => Console.WriteLine(i.Name()));
            Console.WriteLine("I am a vegetarian pizza");
        }
    }
}