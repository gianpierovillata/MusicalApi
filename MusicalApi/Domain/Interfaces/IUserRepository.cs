namespace MusicalApi.Domain.Interfaces;
using MusicalApi.Domain.Entities;

public interface IUserRepository
{
    // Define methods for user repository

    public Task<List<User>> GetAllUsersAsync();
  //  public Task<List<User>> GetUserByIdAsync(int id);
}