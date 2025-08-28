using BTL_WNC.Data;
using BTL_WNC.Models;
using BTL_WNC.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace BTL_WNC.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return  _context.Users.FirstOrDefault(u => u.Email == email);
        }
        
    }
}
