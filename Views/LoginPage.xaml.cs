using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly AuthService _authService;

        public LoginPage(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            LoginBtn.IsEnabled = false;

            try
            {
                var username = UsernameEntry.Text?.Trim() ?? "";
                var password = PasswordEntry.Text ?? "";

                var (success, message) = await _authService.LoginAsync(username, password);

                if (success)
                {
                    ErrorFrame.IsVisible = false;
                    // Navigate to the main app shell
                    Application.Current!.MainPage = new AppShell(_authService);
                }
                else
                {
                    ErrorLabel.Text = message;
                    ErrorFrame.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = $"Error: {ex.Message}";
                ErrorFrame.IsVisible = true;
            }
            finally
            {
                LoginBtn.IsEnabled = true;
            }
        }

        private async void OnRegisterClicked(object? sender, EventArgs e)
        {
            var registerPage = new RegisterPage(
                App.ServiceProvider!.GetRequiredService<AuthService>());
            await Navigation.PushAsync(registerPage);
        }
    }
}
