using System;

namespace AbstractFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            ToppingFactory standardToppingFactory = ToppingFactoryFactory.GetToppingFactory("standard");
            ToppingFactory mexicanToppingFactory = ToppingFactoryFactory.GetToppingFactory("mexican");
            ToppingFactory turkishToppingFactory = ToppingFactoryFactory.GetToppingFactory("turkish");

            Console.WriteLine("=======");
            Pizza p1 = PizzaFactory.GetPizza("vegetarian", standardToppingFactory);
            Console.WriteLine("=======");
            Pizza p2 = PizzaFactory.GetPizza("cheese", mexicanToppingFactory);
            Console.WriteLine("=======");
            Pizza p3 = PizzaFactory.GetPizza("pepperoni", turkishToppingFactory);
            Console.WriteLine("=======");
        }
    }
}