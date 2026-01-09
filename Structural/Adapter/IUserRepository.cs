namespace Adapter
{
    public interface IUserRepository
    {
        User GetUser(string email);
    }
}