using System;

namespace Adapter
{
    public class Program
    {
        static void Main(string[] args)
        {
            IUserRepository userRepository = new UserRepository();
            ILegacyUserService legacyUserService = new LegacyUserService();

            IUserService userService = new UserServiceAdapter(legacyUserService, userRepository);

            User user = userService.GetUser("email@email.com");

            Console.WriteLine(user.ToString());
        }
    }
}