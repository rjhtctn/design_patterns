namespace Adapter
{
    public class UserServiceAdapter : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILegacyUserService _legacyUserService;

        public UserServiceAdapter(ILegacyUserService legacyUserService,IUserRepository userRepository)
        {
            _legacyUserService = legacyUserService;
            _userRepository = userRepository;
        }

        public User GetUser(string email)
        {
            User user = _userRepository.GetUser(email);
            LegacyUser legacyUser = _legacyUserService.GetUser(user.Id);
            user.Username = legacyUser.Username;
            user.Name = legacyUser.Name;
            user.Lastname = legacyUser.Lastname;
            return user;
        }
    }
}