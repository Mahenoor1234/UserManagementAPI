using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    // In-memory store seeded with sample users for demo/testing purposes
    private readonly List<User> _users = new()
    {
        new User { Id = 1, FirstName = "Alice",   LastName = "Smith",   Email = "alice@example.com",   PhoneNumber = "555-0101", Role = "Admin",  CreatedAt = DateTime.UtcNow },
        new User { Id = 2, FirstName = "Bob",     LastName = "Johnson", Email = "bob@example.com",     PhoneNumber = "555-0102", Role = "User",   CreatedAt = DateTime.UtcNow },
        new User { Id = 3, FirstName = "Carol",   LastName = "Williams",Email = "carol@example.com",   PhoneNumber = "555-0103", Role = "User",   CreatedAt = DateTime.UtcNow },
    };

    private int _nextId = 4;

    public IEnumerable<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Create(CreateUserRequest request)
    {
        if (_users.Any(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"A user with email '{request.Email}' already exists.");

        var user = new User
        {
            Id          = _nextId++,
            FirstName   = request.FirstName,
            LastName    = request.LastName,
            Email       = request.Email,
            PhoneNumber = request.PhoneNumber,
            Role        = request.Role,
            CreatedAt   = DateTime.UtcNow,
            IsActive    = true
        };

        _users.Add(user);
        return user;
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null) return null;

        if (request.FirstName   is not null) user.FirstName   = request.FirstName;
        if (request.LastName    is not null) user.LastName    = request.LastName;
        if (request.Email       is not null) user.Email       = request.Email;
        if (request.PhoneNumber is not null) user.PhoneNumber = request.PhoneNumber;
        if (request.Role        is not null) user.Role        = request.Role;
        if (request.IsActive    is not null) user.IsActive    = request.IsActive.Value;

        return user;
    }

    public bool Delete(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null) return false;

        _users.Remove(user);
        return true;
    }
}
