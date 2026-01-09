using System.Collections.Generic;

namespace AbstractFactory
{
    public abstract class ToppingFactory
    {
        public abstract ICheese GetCheese();
        public abstract ISauce GetSauce();
        public List<IIngredient> GetIngredients()
        {
            List<IIngredient> ingredients = new List<IIngredient>();
            ICheese cheese = GetCheese();
            ISauce sauce = GetSauce();
            if (cheese != null)
            {
                ingredients.Add(cheese);
            }
            if (sauce != null)
            {
                ingredients.Add(sauce);
            }
            return ingredients;
        }
    }
}