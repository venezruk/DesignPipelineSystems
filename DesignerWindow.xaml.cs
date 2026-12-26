using DesignPipelineSystems.Models;
using DesignPipelineSystems.Pages;
using DesignPipelineSystems.Pages.Designer;
using DesignPipelineSystems.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DesignPipelineSystems;

public sealed partial class DesignerWindow : Window
{
    public DesignerWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        AppWindow.SetIcon("Assets/AppIcon.ico");

        NavView.Loaded += (sender, args) =>
        {
            if (NavView.SettingsItem is NavigationViewItem settingsItem)
            {
                settingsItem.Content = "Настройки";
            }
        };
    }

    private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
    {
        NavView.IsPaneOpen = !NavView.IsPaneOpen;
    }

    private void TitleBar_BackRequested(TitleBar sender, object args)
    {
        NavFrame.GoBack();
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        var user = AppServices.Auth.CurrentUser;

        if (args.IsSettingsSelected)
        {
            NavFrame.Navigate(typeof(SettingsPage), user);
            return;
        }

        if (args.SelectedItem is NavigationViewItem item)
        {
            switch (item.Tag)
            {
                case "home":
                    NavFrame.Navigate(typeof(HomePage), user);
                    break;
                case "input":
                    NavFrame.Navigate(typeof(InputParametersPage), user);
                    break;
                case "design":
                    NavFrame.Navigate(typeof(PipelineDesignPage), user);
                    break;
                case "check":
                    NavFrame.Navigate(typeof(CheckPipelinePage), user);
                    break;
                case "properties":
                    NavFrame.Navigate(typeof(PropertiesPage), user);
                    break;
                case "designs":
                    NavFrame.Navigate(typeof(ViewDesignsPage), user);
                    break;
                case "about":
                    NavFrame.Navigate(typeof(AboutPage), user);
                    break;
                default:
                    throw new InvalidOperationException($"Unknown navigation item tag: {item.Tag}");
            }
        }
    }
}