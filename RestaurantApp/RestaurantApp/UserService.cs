using RestaurantApp;
using System.Linq;

namespace RestaurantApp
{
    public static class UserService
    {
        public static string AddUser(string username, string password, string role)
        {
            using (var context = new RestaurantContext())
            {
                // проверка на уникальность имени пользователя
                if (context.Users.Any(u => u.Username == username))
                {
                    return "Username already exists.";
                }

                // хеширование пароля
                string hashedPassword = PasswordHelper.HashPassword(password);

                // добавление пользователя
                var newUser = new User
                {
                    Username = username,
                    PasswordHash = hashedPassword,
                    Role = role
                };

                context.Users.Add(newUser);
                context.SaveChanges();

                return "User successfully added.";
            }
        }
    }
}
