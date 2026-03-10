// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public int Age { get; set; }
}

// Repositories/UserRepository.cs
public class UserRepository
{
    private readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Age = 28, CreatedAt = DateTime.UtcNow },
        new User { Id = 2, Name = "Bob Smith",    Email = "bob@example.com",   Age = 35, CreatedAt = DateTime.UtcNow },
    };

    private int _nextId = 3;

    public List<User> GetAll() => _users;

    public User? GetById(int id) =>
        _users.FirstOrDefault(u => u.Id == id);

    public User Create(string name, string email, int age)
    {
        var user = new User
        {
            Id        = _nextId++,
            Name      = name,
            Email     = email,
            Age       = age,
            CreatedAt = DateTime.UtcNow
        };
        _users.Add(user);
        return user;
    }

    public User? Update(int id, string name, string email, int age)
    {
        var user = GetById(id);
        if (user is null) return null;

        user.Name  = name;
        user.Email = email;
        user.Age   = age;
        return user;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null) return false;

        _users.Remove(user);
        return true;
    }
}
