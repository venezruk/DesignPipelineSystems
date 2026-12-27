using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems.Pages.Admin;

public sealed partial class UsersPage : Page
{
    private User? _selected;

    public UsersPage()
    {
        InitializeComponent();
        Refresh();
    }

    private void Refresh()
    {
        UsersList.ItemsSource = null;
        UsersList.ItemsSource = AppServices.Users.GetAll();
    }

    private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = UsersList.SelectedItem as User;
        if (_selected is null) return;
        LoginBox.Text = _selected.Login;
        PasswordBox.Text = _selected.Password;
        NameBox.Text = _selected.DisplayName;
        PositionBox.Text = _selected.Position;
        RoleBox.SelectedIndex = _selected.Role == UserRole.Administrator ? 1 : 0;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LoginBox.Text)) return;
        AppServices.Users.Add(new User
        {
            Login = LoginBox.Text.Trim(),
            Password = PasswordBox.Text,
            DisplayName = NameBox.Text,
            Position = PositionBox.Text,
            Role = RoleBox.SelectedIndex == 1 ? UserRole.Administrator : UserRole.Designer
        });
        Refresh();
        StatusText.Text = "Пользователь добавлен";
    }

    private void Update_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        _selected.Login = LoginBox.Text.Trim();
        _selected.Password = PasswordBox.Text;
        _selected.DisplayName = NameBox.Text;
        _selected.Position = PositionBox.Text;
        _selected.Role = RoleBox.SelectedIndex == 1 ? UserRole.Administrator : UserRole.Designer;
        AppServices.Users.Update(_selected);
        Refresh();
        StatusText.Text = "Пользователь изменён";
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is null) return;
        AppServices.Users.Delete(_selected.Id);
        Refresh();
        StatusText.Text = "Пользователь удалён";
    }
}