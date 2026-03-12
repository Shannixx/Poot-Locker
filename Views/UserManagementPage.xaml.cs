using Poot_Locker.Models;
using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    public partial class UserManagementPage : ContentPage
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;

        public UserManagementPage(DatabaseService db, AuthService auth)
        {
            InitializeComponent();
            _db = db;
            _auth = auth;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Block non-admin users
            if (!_auth.IsAdmin)
            {
                await DisplayAlert("Access Denied",
                    "You do not have permission to access User Management.",
                    "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            var users = await _db.GetActiveUsersAsync();
            UsersCollection.ItemsSource = users;
        }

        private async void OnToggleRoleClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is User user)
            {
                // Prevent changing own role
                if (user.Id == _auth.CurrentUser?.Id)
                {
                    await DisplayAlert("Warning", "You cannot change your own role.", "OK");
                    return;
                }

                var newRole = user.Role == "Admin" ? "User" : "Admin";
                bool confirm = await DisplayAlert("Change Role",
                    $"Change {user.Username}'s role from {user.Role} to {newRole}?",
                    "Yes", "Cancel");

                if (confirm)
                {
                    user.Role = newRole;
                    await _db.SaveUserAsync(user);
                    await LoadUsersAsync();
                }
            }
        }

        private async void OnDeleteUserClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is User user)
            {
                // Prevent deleting self
                if (user.Id == _auth.CurrentUser?.Id)
                {
                    await DisplayAlert("Warning", "You cannot delete your own account.", "OK");
                    return;
                }

                bool confirm = await DisplayAlert("⚠️ Delete User",
                    $"Are you sure you want to delete user \"{user.Username}\"? This action cannot be undone.",
                    "Delete", "Cancel");

                if (confirm)
                {
                    await _db.HardDeleteUserAsync(user);
                    await LoadUsersAsync();
                }
            }
        }
    }
}
