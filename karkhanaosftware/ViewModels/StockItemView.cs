using karkhanaosftware;
using karkhanaosftware.Commands;
using karkhanaosftware.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace karkhanaosoftware.ViewModels
{
    /// <summary>
    /// ViewModel for Product Management / Stock Items
    /// Handles:
    /// - Loading products from DB
    /// - Live search popup under TextBox
    /// - Selecting product and filling fields
    /// - Adding new products
    /// </summary>
    class StockItemView : INotifyPropertyChanged
    {
        // =========================
        // ALL PRODUCTS (FROM DB)
        // =========================
        public ObservableCollection<StockItem> StockItems { get; set; }
            = new ObservableCollection<StockItem>();

        // =========================
        // FILTERED PRODUCTS (FOR POPUP)
        // =========================
        public ObservableCollection<StockItem> FilteredProducts { get; set; }
            = new ObservableCollection<StockItem>();

        // =========================
        // SELECTED PRODUCT (FROM POPUP)
        // =========================
        private StockItem _selectedProduct;
        public StockItem SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                _selectedProduct = value;

                // When user selects a product from popup
                if (value != null)
                {
                    // Fill search textbox
                    SearchText = value.Product_Id.ToString();

                    // Fill ProductName textbox
                    ProductName = value.Product_Name;

                    // Close popup
                    IsSearchPopupOpen = false;
                }

                OnPropertyChanged(nameof(SelectedProduct));
            }
        }

        // =========================
        // SEARCH TEXT (BOUND TO SEARCH TEXTBOX)
        // =========================
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));

                    // Filter products whenever user types
                    FilterProducts();
                }
            }
        }

        // =========================
        // POPUP VISIBILITY
        // =========================
        private bool _isSearchPopupOpen;
        public bool IsSearchPopupOpen
        {
            get => _isSearchPopupOpen;
            set
            {
                _isSearchPopupOpen = value;
                OnPropertyChanged(nameof(IsSearchPopupOpen));
            }
        }

        // =========================
        // PRODUCT NAME (MAIN INPUT)
        // =========================
        private readonly StockItem stockItem = new StockItem();
        public string ProductName
        {
            get => stockItem.Product_Name;
            set
            {
                if (stockItem.Product_Name != value)
                {
                    stockItem.Product_Name = value;
                    OnPropertyChanged(nameof(ProductName));
                    addCommand?.RaiseCanExecuteChanged();
                }
            }
        }

        // =========================
        // COMMANDS
        // =========================
        private RelyCommands addCommand;
        public RelyCommands AddStockItem => addCommand;

        // =========================
        // CONSTRUCTOR
        // =========================
        public StockItemView()
        {
            // Add product command
            addCommand = new RelyCommands(AddStockItemExecute, CanAddStockItem);

            // Load products once at startup
            LoadProducts();
        }

        // =========================
        // FILTER PRODUCTS FOR POPUP
        // =========================
        private void FilterProducts()
        {
            FilteredProducts.Clear();

            // If search box is empty → close popup
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                IsSearchPopupOpen = false;
                return;
            }

            // Filter by product name (case-insensitive)
            var results = StockItems
                .Where(p => p.Product_Name
                .Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Add filtered results
            foreach (var item in results)
                FilteredProducts.Add(item);

            // Show popup only if results exist
            IsSearchPopupOpen = FilteredProducts.Any();
        }

        // =========================
        // LOAD PRODUCTS FROM DATABASE
        // =========================
        private void LoadProducts()
        {
            try
            {
                using SqlConnection con = DBConn.GetConnection();
                using SqlCommand cmd = con.CreateCommand();

                cmd.CommandText = "SELECT Product_Id, Product_Name FROM ProductNames";

                using SqlDataReader reader = cmd.ExecuteReader();

                StockItems.Clear();

                while (reader.Read())
                {
                    StockItems.Add(new StockItem
                    {
                        Product_Id = reader.GetInt32(0),
                        Product_Name = reader.GetString(1)
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error");
            }
        }

        // =========================
        // ADD PRODUCT
        // =========================
        private bool CanAddStockItem(object obj)
            => !string.IsNullOrWhiteSpace(ProductName);

        private void AddStockItemExecute(object obj)
        {
            try
            {
                using SqlConnection con = DBConn.GetConnection();
                using SqlCommand cmd = con.CreateCommand();

                cmd.CommandText =
                    "INSERT INTO ProductNames (Product_Name) VALUES (@Product_Name)";

                cmd.Parameters.AddWithValue("@Product_Name", ProductName);

                cmd.ExecuteNonQuery();

                // Clear input
                ProductName = string.Empty;

                // Reload products
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Insert Error");
            }
        }

        // =========================
        // INotifyPropertyChanged
        // =========================
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
