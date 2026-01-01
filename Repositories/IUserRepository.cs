using ChatApp.Models;

namespace ChatApp.Repositories
{
    public interface IUserRepository
    {
        Task<Users?> GetUserByIdAsync(int userId);
        Task<Users?> GetUserByEmailAsync(string email);
        Task AddUserAsync(Users user);
        Task<IEnumerable<Users>> GetAllUsersAsync();
    }
}
