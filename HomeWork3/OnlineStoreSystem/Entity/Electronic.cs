

using OnlineStoreSystem.Interfaces;

namespace OnlineStoreSystem.Entity
{
    public class Electronic : Product, IDiscountable

    {
        public int WarrantyPeriod { get; set; }

        public void ApplyDiscount(decimal percentage)
        {
            Price -= Price * (percentage / 100);
        }

        public Electronic(string name, decimal price, int warrantyPeriod): base(name, price)
    
        {
            WarrantyPeriod = warrantyPeriod;
        }
        public override string GetProductDetails()
        {
            return base.GetProductDetails() + $", Warranty: {WarrantyPeriod} months";
        }


    }
}
