namespace Adapter
{
    public class LegacyUserService : ILegacyUserService
    {
        public LegacyUser GetUser(int id)
        {
            return new LegacyUser { };
        }
    }
}