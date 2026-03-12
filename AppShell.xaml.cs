using Poot_Locker.Services;
using Poot_Locker.Views;

namespace Poot_Locker
{
    public partial class AppShell : Shell
    {
        private readonly AuthService _authService;

        public AppShell(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            // Register routes for navigation
            Routing.RegisterRoute(nameof(CreateView), typeof(CreateView));
            Routing.RegisterRoute(nameof(UpdateView), typeof(UpdateView));

            // Set user info in flyout header
            if (_authService.CurrentUser != null)
            {
                UserInfoLabel.Text = $"Logged in as: {_authService.CurrentUser.Username} ({_authService.CurrentUser.Role})";
            }

            // Hide User Management for non-admin users
            UserManagementFlyout.IsVisible = _authService.IsAdmin;
        }

        private async void OnLogoutClicked(object? sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout",
                "Are you sure you want to logout?",
                "Yes", "Cancel");

            if (confirm)
            {
                _authService.Logout();
                Application.Current!.MainPage = new NavigationPage(
                    App.ServiceProvider!.GetRequiredService<LoginPage>());
            }
        }
    }
}
