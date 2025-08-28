using BTL_WNC.Models;

namespace BTL_WNC.Repositories.Interface
{
    public interface IUserRepository
    {
        //lấy user theo email
        Task<User> GetUserByEmailAsync(string email);
    }
}
