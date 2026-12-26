using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IUserRepository
{
    IReadOnlyList<User> GetAll();
    User? FindByLogin(string login);
    void Add(User user);
    void Update(User user);
    void Delete(int id);
}

public sealed class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = new()
    {
        new User
        {
            Id = 1,
            Login = "designer",
            Password = "123",
            DisplayName = "Иван Проектировщик",
            Position = "Инженер-проектировщик",
            Role = UserRole.Designer
        },
        new User
        {
            Id = 2,
            Login = "admin",
            Password = "123",
            DisplayName = "Пётр Администратор",
            Position = "Системный администратор",
            Role = UserRole.Administrator
        },
        new User
        {
            Id = 3,
            Login = "designer2",
            Password = "123",
            DisplayName = "Анна Проектировщик",
            Position = "Ведущий инженер-проектировщик",
            Role = UserRole.Designer
        }
    };

    public IReadOnlyList<User> GetAll() => _users;

    public User? FindByLogin(string login) =>
        _users.FirstOrDefault(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase));

    public void Add(User user)
    {
        user.Id = _users.Count + 1;
        _users.Add(user);
    }

    public void Update(User user)
    {
        var idx = _users.FindIndex(u => u.Id == user.Id);
        if (idx >= 0) _users[idx] = user;
    }

    public void Delete(int id) => _users.RemoveAll(u => u.Id == id);
}