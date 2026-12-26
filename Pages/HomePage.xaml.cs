using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace DesignPipelineSystems.Pages;

public sealed partial class HomePage : Page
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        User? user = e.Parameter as User ?? AppServices.Auth.CurrentUser;

        if (user is null)
        {
            GreetingText.Text = "Пользователь не авторизован";
            return;
        }

        GreetingText.Text = $"Здравствуйте, {user.DisplayName}!";
        UserInfoText.Text = $"Логин: {user.Login}";
        RoleInfoText.Text = $"Должность: {user.Position}";
    }
}