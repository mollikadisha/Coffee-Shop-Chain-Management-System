namespace CoffeeShopChain.Models
{
    public abstract class User
    {
        private int userId;
        private string fullName;
        private string email;
        private string password;
        private string phone;
        private string address;
        private string userType;
        private string status;

        public int UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public string UserType
        {
            get { return userType; }
            set { userType = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        protected User()
        {
            status = "Active";
        }

        protected User(int userId, string fullName, string email, string userType, string status)
        {
            this.userId = userId;
            this.fullName = fullName;
            this.email = email;
            this.userType = userType;
            this.status = status;
        }

        protected User(int userId, string fullName, string email, string password, string phone, string address, string userType, string status)
        {
            this.userId = userId;
            this.fullName = fullName;
            this.email = email;
            this.password = password;
            this.phone = phone;
            this.address = address;
            this.userType = userType;
            this.status = status;
        }

        public abstract string GetDashboardTitle();
    }
}
