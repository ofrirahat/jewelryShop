using Jewelry.DAL;

namespace Jewelry.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }

        public User(int userId, string fullName, string email, string password, bool isAdmin)
        {
            UserId = userId;
            FullName = fullName;
            Email = email;
            Password = password;
            IsAdmin = isAdmin;
        }

        public User()
        {

        }
        public static User RegisterUser(User user)
        {
            DBservices dbs = new DBservices();
            return dbs.RegisterUser(user);
        }

        public static User LoginUser(string email, string password)
        {
            DBservices dbs = new DBservices();
            return dbs.LoginUser(email, password);
        }
    }

}
