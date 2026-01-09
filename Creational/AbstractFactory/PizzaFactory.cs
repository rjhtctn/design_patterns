using System;
using System.Collections.Generic;

namespace AbstractFactory
{
    public class PizzaFactory
    {
        public static Pizza GetPizza(string type, ToppingFactory toppingFactory)
        {
            List<IIngredient> ingredients = toppingFactory.GetIngredients();
            Pizza pizza = type.ToLower() switch
            {
                "cheese" => new CheesePizza(ingredients),
                "pepperoni" => new PepperoniPizza(ingredients),
                "vegetarian" => new VegetarianPizza(ingredients),
                _ => throw new ArgumentException("No such pizza")
            };

            pizza.Bake();
            return pizza;
        }
    }
}