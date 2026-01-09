using System;

namespace Decorator
{
    public class DecoratorDemo
    {
        public void Run()
        {
            Coffee latte = new Latte();
            Coffee colombian = new ColombianCoffee();

            Console.WriteLine(string.Format("Order is ready\n- {0}: {1:F2}\n- {2}: {3:F2}\nTotal: {4:F2}",
                latte.GetName(),
                latte.GetPrice(),
                colombian.GetName(),
                colombian.GetPrice(),
                latte.GetPrice() + colombian.GetPrice()));
        }
    }
}