namespace AbstractFactory
{
    public class MexicanToppingFactory : ToppingFactory
    {
        public override ICheese GetCheese()
        {
            return new GoatCheese();
        }

        public override ISauce GetSauce()
        {
            return new MexicanSauce();
        }
    }
}