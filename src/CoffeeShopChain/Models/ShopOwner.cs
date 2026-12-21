namespace CoffeeShopChain.Models
{
    public class ShopOwner : User
    {
        private int shopId;
        private string shopName;

        public int ShopId
        {
            get { return shopId; }
            set { shopId = value; }
        }

        public string ShopName
        {
            get { return shopName; }
            set { shopName = value; }
        }

        public ShopOwner() : base()
        {
            UserType = "Admin";
        }

        public ShopOwner(int userId, string fullName, string email, string status, int shopId, string shopName)
            : base(userId, fullName, email, "Admin", status)
        {
            this.shopId = shopId;
            this.shopName = shopName;
        }

        public ShopOwner(int userId, string fullName, string email, string password, string phone, string address, string status, int shopId, string shopName)
            : base(userId, fullName, email, password, phone, address, "Admin", status)
        {
            this.shopId = shopId;
            this.shopName = shopName;
        }

        public override string GetDashboardTitle()
        {
            if (string.IsNullOrWhiteSpace(ShopName))
            {
                return "Branch Admin - Managed by " + FullName;
            }
            return ShopName + " - Managed by " + FullName;
        }
    }
}
