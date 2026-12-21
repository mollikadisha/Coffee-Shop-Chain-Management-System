namespace CoffeeShopChain.Models
{
    public class Shop
    {
        public int ShopId { get; set; }
        public int OwnerId { get; set; }
        public string ShopName { get; set; }
        public string Location { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }

        public Shop()
        {
            Status = "Pending";
        }

        public Shop(int shopId, int ownerId, string shopName, string location, string address, string phone, string status)
        {
            ShopId = shopId;
            OwnerId = ownerId;
            ShopName = shopName;
            Location = location;
            Address = address;
            Phone = phone;
            Status = status;
        }
    }
}
