using DesignPipelineSystems.Models;
using DesignPipelineSystems.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace DesignPipelineSystems.Pages;

public sealed partial class SettingsPage : Page
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        User? user = e.Parameter as User ?? AppServices.Auth.CurrentUser;

        if (user is not null)
        {
            UserSettingsText.Text = $"Пользователь: {user.DisplayName} ({user.Login})";
            PositionSettingsText.Text = $"Должность: {user.Position}";
            RoleSettingsText.Text = $"Роль: {user.Role}";
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = $"Настройки сохранены (заглушка). Подсказки: {ShowHintsCheckBox.IsChecked}, автосохранение: {AutoSaveCheckBox.IsChecked}";
    }
}