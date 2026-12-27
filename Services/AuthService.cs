using DesignPipelineSystems.Models;

namespace DesignPipelineSystems.Services;

public sealed class AuthService : IAuthService
{
    public User? CurrentUser { get; private set; }

    public User? Login(string login, string password)
    {
        var user = AppServices.Users.FindByLogin(login);
        if (user is null) return null;
        if (user.Password != password) return null;
        CurrentUser = user;
        return user;
    }

    public void Logout() => CurrentUser = null;
}