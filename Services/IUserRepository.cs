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