using CoffeeShopChain.Models;

namespace CoffeeShopChain.Data
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static int? CurrentShopId { get; set; }
        public static string CurrentShopName { get; set; }

        public static void Clear()
        {
            CurrentUser = null;
            CurrentShopId = null;
            CurrentShopName = null;
        }
    }
}
