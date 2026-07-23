using System;

namespace DIP_OnlineShop
{
    class Electronic : Product
    {
        public int WarrantyPeriod;

        public override void GetProductDetails()
        {
            Console.WriteLine("Information Product");
            Console.WriteLine($"Name : {Name}");
            Console.WriteLine($"Warranty Period : {WarrantyPeriod}");
            Console.WriteLine($"Original Price : {Price}");
            Console.WriteLine($"Discounted Price : {FinalPrice}");
            Console.WriteLine("---------------------------------------");
        }
    }
}