namespace CoffeeShopChain.Models
{
    public class SuperAdmin : User
    {
        public SuperAdmin() : base()
        {
            UserType = "SuperAdmin";
        }

        public SuperAdmin(int userId, string fullName, string email, string status)
            : base(userId, fullName, email, "SuperAdmin", status)
        {
        }

        public SuperAdmin(int userId, string fullName, string email, string password, string phone, string address, string status)
            : base(userId, fullName, email, password, phone, address, "SuperAdmin", status)
        {
        }

        public override string GetDashboardTitle()
        {
            return "Super Admin Dashboard - Welcome, " + FullName;
        }
    }
}
