using ChatApp.API;
using ChatApp.Models;

public interface IUserService
{
    Task<IEnumerable<Users>> GetAllUsersAsync();
    Task<Users?> GetUserAsync(int userId);
    Task<Users?> GetUserByEmailAsync(string email);
    Task CreateUserAsync(Users user);
}
