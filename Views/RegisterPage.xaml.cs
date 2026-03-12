using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly AuthService _authService;

        public RegisterPage(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void OnRegisterClicked(object? sender, EventArgs e)
        {
            RegisterBtn.IsEnabled = false;
            ErrorFrame.IsVisible = false;
            SuccessFrame.IsVisible = false;

            try
            {
                var username = UsernameEntry.Text?.Trim() ?? "";
                var password = PasswordEntry.Text ?? "";
                var confirmPassword = ConfirmPasswordEntry.Text ?? "";
                var email = EmailEntry.Text?.Trim() ?? "";

                var (success, message) = await _authService.RegisterAsync(
                    username, password, confirmPassword, email);

                if (success)
                {
                    SuccessLabel.Text = message;
                    SuccessFrame.IsVisible = true;

                    // Clear all fields
                    UsernameEntry.Text = "";
                    EmailEntry.Text = "";
                    PasswordEntry.Text = "";
                    ConfirmPasswordEntry.Text = "";

                    // Navigate back to login after a short delay
                    await Task.Delay(1500);
                    await Navigation.PopAsync();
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
                RegisterBtn.IsEnabled = true;
            }
        }

        private async void OnBackToLoginClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
