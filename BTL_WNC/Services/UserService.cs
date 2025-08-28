using BTL_WNC.Models;
using BTL_WNC.Repositories.Interface;
using BTL_WNC.Services;
using BTL_WNC.Services.Interface;

namespace BTL_WNC.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }
        
    }
}
