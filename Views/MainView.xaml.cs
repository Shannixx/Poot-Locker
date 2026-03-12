using Poot_Locker.Models;
using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    public partial class MainView : ContentPage
    {
        private readonly DatabaseService _db;
        private readonly AuthService _auth;
        private List<Product> _allProducts = new();

        public MainView(DatabaseService db, AuthService auth)
        {
            InitializeComponent();
            _db = db;
            _auth = auth;

            // Show deleted toggle only for admin
            ShowDeletedToggle.IsVisible = _auth.IsAdmin;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            bool showDeleted = ShowDeletedSwitch.IsToggled && _auth.IsAdmin;

            if (showDeleted)
                _allProducts = await _db.GetAllProductsIncludingDeletedAsync();
            else
                _allProducts = await _db.GetActiveProductsAsync();

            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            var searchText = SearchBar.Text?.Trim().ToLowerInvariant() ?? "";

            if (string.IsNullOrEmpty(searchText))
            {
                ProductsCollection.ItemsSource = _allProducts;
            }
            else
            {
                ProductsCollection.ItemsSource = _allProducts
                    .Where(p => p.Name.ToLowerInvariant().Contains(searchText)
                             || p.Category.ToLowerInvariant().Contains(searchText)
                             || p.Description.ToLowerInvariant().Contains(searchText))
                    .ToList();
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplySearchFilter();
        }

        private async void OnShowDeletedToggled(object? sender, ToggledEventArgs e)
        {
            await LoadProductsAsync();
        }

        private async void OnAddProductClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CreateView));
        }

        private async void OnEditClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "Product", product }
                };
                await Shell.Current.GoToAsync(nameof(UpdateView), navigationParameter);
            }
        }

        private async void OnSoftDeleteClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                bool confirm = await DisplayAlert("Soft Delete",
                    $"Mark \"{product.Name}\" as deleted? It can be restored later.",
                    "Yes", "Cancel");

                if (confirm)
                {
                    await _db.SoftDeleteProductAsync(product);
                    await LoadProductsAsync();
                }
            }
        }

        private async void OnRestoreClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                await _db.RestoreProductAsync(product);
                await LoadProductsAsync();
            }
        }

        private async void OnHardDeleteClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                bool confirm = await DisplayAlert("⚠️ Permanent Delete",
                    $"Are you sure you want to PERMANENTLY delete \"{product.Name}\"? This action cannot be undone.",
                    "Delete Forever", "Cancel");

                if (confirm)
                {
                    await _db.HardDeleteProductAsync(product);
                    await LoadProductsAsync();
                }
            }
        }
    }
}
