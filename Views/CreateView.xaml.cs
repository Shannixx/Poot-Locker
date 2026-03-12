using Poot_Locker.Models;
using Poot_Locker.Services;

namespace Poot_Locker.Views
{
    public partial class CreateView : ContentPage
    {
        private readonly DatabaseService _db;

        public CreateView(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            SaveBtn.IsEnabled = false;
            ErrorFrame.IsVisible = false;

            try
            {
                // Validation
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

                var product = new Product
                {
                    Name = name,
                    Description = description,
                    Price = price,
                    Quantity = quantity,
                    Category = category
                };

                await _db.SaveProductAsync(product);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
            finally
            {
                SaveBtn.IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            ErrorLabel.Text = message;
            ErrorFrame.IsVisible = true;
            SaveBtn.IsEnabled = true;
        }

        private async void OnCancelClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
