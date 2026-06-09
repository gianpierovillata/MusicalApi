namespace MusicalApi.Infrastructure.Repositories;
using MusicalApi.Domain.Entities;
using MusicalApi.Domain.Interfaces;

public class UserRepository:IUserRepository
{
    // Implementation for user repository
    private readonly List<User> _users = new List<User>
    {
        new User { Id = 1, Name = "John Doe", Email = "john.doe@example.com" ,Password = "password123", role = Role.User},
        new User { Id = 2, Name = "Jane Smith", Email = "jane.smith@example.com", Password = "password456", role = Role.User }
    };

    public Task<List<User>> GetAllUsersAsync()
    {
        return Task.FromResult(_users);
    }

    
}