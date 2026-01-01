using ChatApp.Models;
using ChatApp.Repositories;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository) => _userRepository = userRepository;

    public async Task CreateUserAsync(Users user)
    {
        // You can add password hashing here
        await _userRepository.AddUserAsync(user);
    }

    public async Task<IEnumerable<Users>> GetAllUsersAsync() => await _userRepository.GetAllUsersAsync();
    public async Task<Users?> GetUserAsync(int userId) => await _userRepository.GetUserByIdAsync(userId);

    public async Task<Users?> GetUserByEmailAsync(string email) => await _userRepository.GetUserByEmailAsync(email);
}
