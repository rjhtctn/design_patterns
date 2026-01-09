namespace Factory
{
    class Factory
    {
        public Coupon GetCoupon(int points)
        {
            if (points < 50)
            {
                return new FoodCoupon();
            }
            return new ElectronicsCoupon();
        }
    }
}   