using System;

namespace DIP_OnlineShop
{
    abstract class Product
    {
        public string Name;
        public double Price;
        public double FinalPrice;

        
        public IDiscount Discount;

        
        public void ApplyDiscount()
        {
            FinalPrice = Discount.ApplyDiscount(Price);
        }

        public abstract void GetProductDetails();
    }
}