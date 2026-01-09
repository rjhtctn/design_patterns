using System;

namespace Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Factory factory = new Factory();
            Coupon coupon1 = factory.GetCoupon(30);
            Console.WriteLine($"Coupon code: {coupon1.Code()}, message: {coupon1.Message()}");

            Coupon coupon2 = factory.GetCoupon(50);
            Console.WriteLine($"Coupon code: {coupon2.Code()}, message: {coupon2.Message()}");
        }
    }
}