namespace MusicalApi.Api.Controllers;
using MusicalApi.Aplication.Services;
using MusicalApi.Domain.Entities;


public class UserController
{
    private readonly UserServices _userService;

    public UserController(UserServices userService)
    {
        _userService = userService;
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        return _userService.GetAllUsersAsync();
    }
}