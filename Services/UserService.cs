using JWTAuthDemo.Models;

namespace JWTAuthDemo.Services
{
    public class UserService
    {
        private static readonly List<User> Users = new()
        {
            new("admin", "admin123", "Admin"),
            new("user", "user123", "User")
        };

        public User? ValidateUser(string username, string password)
        {
            return Users.FirstOrDefault(x =>
                x.Username == username && x.Password == password);
        }
    }

}
