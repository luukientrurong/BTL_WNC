using BTL_WNC.Models;

namespace BTL_WNC.Services.Interface
{
    public interface IUserService
    {
        Task<User?> GetUserByEmailAsync(string email);

    }
}
