namespace AbstractFactory
{
    public class TurkishToppingFactory : ToppingFactory
    {
        public override ICheese GetCheese()
        {
            return new FetaCheese();
        }

        public override ISauce GetSauce()
        {
            return new TurkishSauce();
        }
    }
}