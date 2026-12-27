using System.Windows.Forms;

namespace ShopEase
{
    abstract class User
    {
        public int Id { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        protected User(int id, string name, string username)
        {
            Id = id;
            FullName = name;
            Username = username;
        }
        public abstract Form CreateDashboard();
    }

    sealed class Customer : User
    {
        public Customer(int id, string name, string username) : base(id, name, username) { }
        public override Form CreateDashboard() { return new CustomerForm(this); }
    }

    sealed class ShopOwner : User
    {
        public string ShopName { get; private set; }
        public string Location { get; private set; }
        public ShopOwner(int id, string name, string username, string shop, string location)
            : base(id, name, username)
        {
            ShopName = shop;
            Location = location;
        }
        public override Form CreateDashboard() { return new ShopOwnerForm(this); }
    }

    sealed class SuperAdmin : User
    {
        public SuperAdmin(int id, string name, string username) : base(id, name, username) { }
        public override Form CreateDashboard() { return new SuperAdminForm(this); }
    }
}
