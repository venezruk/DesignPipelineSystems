using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class UsersPage : Page
{
    public UsersPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh() => UsersList.ItemsSource = AppServices.Users.GetAll();

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LoginBox.Text)) return;
        AppServices.Users.Add(new User
        {
            Login = LoginBox.Text.Trim(),
            Password = PasswordBox.Text,
            DisplayName = NameBox.Text,
            Role = RoleBox.SelectedIndex == 1 ? UserRole.Administrator : UserRole.Designer
        });
        Refresh();
    }
}