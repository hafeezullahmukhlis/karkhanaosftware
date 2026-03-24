using System.ComponentModel;

namespace karkhanaosftware.Models
{
    public class Purchase : INotifyPropertyChanged
    {
        private StockItem _selectedProduct;
        private decimal _price;
        private decimal _quantity = 1;
        private decimal _discountPercent;
        private bool _isInputRow;

        public bool IsInputRow
        {
            get => _isInputRow;
            set { _isInputRow = value; OnPropertyChanged(nameof(IsInputRow)); }
        }

        public StockItem SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(nameof(SelectedProduct)); OnPropertyChanged(nameof(ProductName)); }
        }

        public string ProductName => SelectedProduct?.Product_Name ?? "";

        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(nameof(Price)); OnPropertyChanged(nameof(Total)); }
        }

        public decimal Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(nameof(Quantity)); OnPropertyChanged(nameof(Total)); }
        }

        public decimal DiscountPercent
        {
            get => _discountPercent;
            set { _discountPercent = value; OnPropertyChanged(nameof(DiscountPercent)); OnPropertyChanged(nameof(Total)); }
        }

        public decimal LineDiscount => (Price * Quantity) * (DiscountPercent / 100);
        public decimal Total => (Price * Quantity) - LineDiscount;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
