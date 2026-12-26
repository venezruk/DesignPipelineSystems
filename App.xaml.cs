using DesignPipelineSystems.Models;
using Microsoft.UI.Xaml;

namespace DesignPipelineSystems;

public partial class App : Application
{
    private Window? _mainWindow;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Closed += LoginWindow_Closed;
        loginWindow.Activate();
    }

    private void LoginWindow_Closed(object sender, WindowEventArgs args)
    {
        if (sender is LoginWindow loginWindow && loginWindow.AuthenticatedUser is User user)
        {
            _mainWindow = user.Role switch
            {
                UserRole.Administrator => new AdministratorWindow(),
                _ => new DesignerWindow()
            };
            _mainWindow.Activate();
        }
        else
        {
            Exit();
        }
    }
}