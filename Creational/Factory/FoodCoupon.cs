using System;

namespace Factory
{
    public class FoodCoupon : Coupon
    {
        public string Code()
        {
            return Guid.NewGuid().ToString();
        }

        public string Message()
        {
            return "I am a food coupon";
        }
    }
}