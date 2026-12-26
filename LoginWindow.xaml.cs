using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems;

public sealed partial class LoginWindow : Window
{
    public User? AuthenticatedUser { get; private set; }

    public LoginWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        AppWindow.SetIcon("Assets/AppIcon.ico");
        AppWindow.Resize(new Windows.Graphics.SizeInt32(460, 360));
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var login = UsernameTextBox.Text?.Trim() ?? "";
        var password = PasswordBox.Password ?? "";

        var user = AppServices.Auth.Login(login, password);
        if (user is not null)
        {
            AuthenticatedUser = user;
            Close();
        }
        else
        {
            ErrorText.Text = "Неверный логин или пароль";
            ErrorText.Visibility = Visibility.Visible;
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        AuthenticatedUser = null;
        Close();
    }
}