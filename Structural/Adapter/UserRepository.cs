namespace Adapter
{
    public class UserRepository : IUserRepository
    {
        public User GetUser(string email)
        {
            return new User { };
        }
    }
}