using Poot_Locker.Models;
using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    [QueryProperty(nameof(ProductParam), "Product")]
    public partial class UpdateView : ContentPage
    {
        private readonly DatabaseService _db;
        private Product? _product;

        public Product ProductParam
        {
            set
            {
                _product = value;
                LoadProduct();
            }
        }

        public UpdateView(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
        }

        private void LoadProduct()
        {
            if (_product == null) return;

            NameEntry.Text = _product.Name;
            DescriptionEditor.Text = _product.Description;
            PriceEntry.Text = _product.Price.ToString("F2");
            QuantityEntry.Text = _product.Quantity.ToString();

            // Set category picker
            var categories = CategoryPicker.ItemsSource as IList<string>;
            if (categories != null)
            {
                var index = -1;
                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i] == _product.Category)
                    {
                        index = i;
                        break;
                    }
                }
                CategoryPicker.SelectedIndex = index;
            }
        }

        private async void OnUpdateClicked(object? sender, EventArgs e)
        {
            if (_product == null) return;

            UpdateBtn.IsEnabled = false;
            ErrorFrame.IsVisible = false;

            try
            {
                var name = NameEntry.Text?.Trim() ?? "";
                var description = DescriptionEditor.Text?.Trim() ?? "";
                var priceText = PriceEntry.Text?.Trim() ?? "";
                var quantityText = QuantityEntry.Text?.Trim() ?? "";
                var category = CategoryPicker.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(name))
                {
                    ShowError("Product name is required.");
                    return;
                }

                if (!decimal.TryParse(priceText, out decimal price) || price < 0)
                {
                    ShowError("Please enter a valid price.");
                    return;
                }

                if (!int.TryParse(quantityText, out int quantity) || quantity < 0)
                {
                    ShowError("Please enter a valid quantity.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(category))
                {
                    ShowError("Please select a category.");
                    return;
                }

                _product.Name = name;
                _product.Description = description;
                _product.Price = price;
                _product.Quantity = quantity;
                _product.Category = category;

                await _db.SaveProductAsync(_product);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
            finally
            {
                UpdateBtn.IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorFrame.IsVisible = true;
            UpdateBtn.IsEnabled = true;
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
