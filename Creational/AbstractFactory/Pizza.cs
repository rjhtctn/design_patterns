using System.Collections.Generic;

namespace AbstractFactory
{
    public abstract class Pizza
    {
        protected List<IIngredient> extraIngredients;

        protected Pizza(List<IIngredient> extraIngredients)
        {
            this.extraIngredients = extraIngredients;
        }

        protected Pizza()
        {
            extraIngredients = null!;
        }

        public abstract void Bake();
    }
}