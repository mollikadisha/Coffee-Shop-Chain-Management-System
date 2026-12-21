namespace CoffeeShopChain.Models
{
    public class Customer : User
    {
        public Customer() : base()
        {
            UserType = "Customer";
        }

        public Customer(int userId, string fullName, string email, string status)
            : base(userId, fullName, email, "Customer", status)
        {
        }

        public Customer(int userId, string fullName, string email, string password, string phone, string address, string status)
            : base(userId, fullName, email, password, phone, address, "Customer", status)
        {
        }

        public override string GetDashboardTitle()
        {
            return "Customer Dashboard - Welcome, " + FullName;
        }
    }
}
