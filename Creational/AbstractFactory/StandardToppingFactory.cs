namespace AbstractFactory
{
    class StandardToppingFactory : ToppingFactory
    {
        public override ICheese GetCheese()
        {
            return null!;
        }

        public override ISauce GetSauce()
        {
            return null!;
        }
    }
}