using System;

namespace Factory
{
    public class ElectronicsCoupon : Coupon
    {
        public string Code()
        {
            return Guid.NewGuid().ToString();
        }

        public string Message()
        {
            return "I am a electronics coupon";
        }
    }
}   