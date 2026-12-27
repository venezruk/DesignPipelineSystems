using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public interface IAuthService
{
    User? CurrentUser { get; }
    User? Login(string login, string password);
    void Logout();
}