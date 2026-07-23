using System;

namespace DIP_OnlineShop
{
    class PurchaseService
    {
        private readonly IEmailService _emailService;

        public PurchaseService(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public void Purchase(Product product)
        {
            product.ApplyDiscount();

            product.GetProductDetails();

            Invoice invoice = new Invoice();
            invoice.ProductName = product.Name;
            invoice.FinalPrice = product.FinalPrice;
            invoice.PurchaseDate = DateTime.Now;

            invoice.PrintInvoice();

            _emailService.SendEmail();
        }
    }
}