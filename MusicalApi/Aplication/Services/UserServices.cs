namespace MusicalApi.Aplication.Services;
using MusicalApi.Domain.Entities;
using MusicalApi.Domain.Interfaces;


public class UserServices
{
    private readonly IUserRepository _userRepository;

    public UserServices(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        return _userRepository.GetAllUsersAsync();
    }

    // Implement methods for user services
}