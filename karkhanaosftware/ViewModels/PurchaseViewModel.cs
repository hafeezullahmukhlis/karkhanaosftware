using karkhanaosftware.AllPrintservices;
using karkhanaosftware.Commands;
using karkhanaosftware.Models;
using karkhanaosoftware.AllPrintservices;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace karkhanaosftware.ViewModels
{
    public class PurchaseViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Purchase> Purchases { get; } = new();
        public ObservableCollection<StockItem> StockItems { get; } = new();
        public ObservableCollection<Supplier> Suppliers { get; } = new();
        public ICommand PrintCommand { get; }
        private readonly IPrintService _printService;

        private Supplier _selectedSupplier;
        public Supplier SelectedSupplier
        {
            get => _selectedSupplier;
            set { _selectedSupplier = value; OnPropertyChanged(nameof(SelectedSupplier)); SaveCommand?.RaiseCanExecuteChanged(); }
        }

        private string _billNumber;
        public string BillNumber
        {
            get => _billNumber;
            set { _billNumber = value; OnPropertyChanged(nameof(BillNumber)); SaveCommand?.RaiseCanExecuteChanged(); }
        }

        private int _totalPurchases;
        public int TotalPurchases { get => _totalPurchases; set { _totalPurchases = value; OnPropertyChanged(nameof(TotalPurchases)); } }

        private decimal _totalAmount;
        public decimal TotalAmount { get => _totalAmount; set { _totalAmount = value; OnPropertyChanged(nameof(TotalAmount)); } }

        public RelyCommands SaveCommand { get; }

        public PurchaseViewModel()
        {
            SaveCommand = new RelyCommands(SaveAll, CanSaveAll);

            _printService = new PurchasePrint();
            PrintCommand = new RelyCommands(Print ,CanPrint);

            Purchases.CollectionChanged += Purchases_CollectionChanged;

            // ALWAYS start with a dedicated input row
            Purchases.Add(new Purchase { IsInputRow = true });

            LoadSuppliers();
            LoadProducts();
        }

        private bool CanPrint(object obj)
        {
            return true;
        }

        private void Print(object parameter)
        {
            if (parameter is DataGrid grid)
            {
                _printService.PrintDataGrid(grid);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using var con = DBConn.GetConnection();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT Supplier_Id, Supplier_Name FROM Supplier";
                using var reader = cmd.ExecuteReader();
                Suppliers.Clear();
                while (reader.Read())
                    Suppliers.Add(new Supplier { Supplier_Id = reader.GetInt32(0), Supplier_Name = reader.GetString(1) });
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadProducts()
        {
            try
            {
                using var con = DBConn.GetConnection();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT Product_Id, Product_Name FROM ProductNames";
                using var reader = cmd.ExecuteReader();
                StockItems.Clear();
                while (reader.Read())
                    StockItems.Add(new StockItem { Product_Id = reader.GetInt32(0), Product_Name = reader.GetString(1) });
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ✅ THE KEY METHOD: commit input row to bottom
        public void CommitInputRow()
        {
            if (Purchases.Count == 0) return;
            var input = Purchases.First(); // first row is input row
            if (input.SelectedProduct == null || input.Price <= 0 || input.Quantity <= 0) return;

            // 1️⃣ Create new object for the new row
            var newRow = new Purchase
            {
                SelectedProduct = input.SelectedProduct,
                Price = input.Price,
                Quantity = input.Quantity,
                DiscountPercent = input.DiscountPercent,
                IsInputRow = false
            };

            // 2️⃣ Add it at the bottom
            Purchases.Add(newRow);

            // 3️⃣ Reset input row (keep the same object, do not remove)
            input.SelectedProduct = null;
            input.Price = 0;
            input.Quantity = 1;
            input.DiscountPercent = 0;

            RecalculateTotals();
            SaveCommand?.RaiseCanExecuteChanged();
        }

        private void Purchases_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
                foreach (Purchase p in e.NewItems)
                    p.PropertyChanged += Purchase_PropertyChanged;
            if (e.OldItems != null)
                foreach (Purchase p in e.OldItems)
                    p.PropertyChanged -= Purchase_PropertyChanged;
        }

        private void Purchase_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var items = Purchases.Where(p => !p.IsInputRow).ToList();
            TotalPurchases = items.Count;
            TotalAmount = items.Sum(p => p.Total);
        }

        private bool CanSaveAll(object obj)
        {
            if (SelectedSupplier == null) return false;
            return Purchases.Any(p => !p.IsInputRow && p.SelectedProduct != null && p.Price > 0);
        }

        private void SaveAll(object obj)
        {
            var items = Purchases.Where(p => !p.IsInputRow).ToList();
            if (!items.Any()) { MessageBox.Show("No items to save."); return; }
            if (SelectedSupplier == null) { MessageBox.Show("Select supplier."); return; }

            try
            {
                using var con = DBConn.GetConnection();
                using var tran = con.BeginTransaction();
                try
                {
                    int purchaseId;
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tran;
                        cmd.CommandText = @"
                        INSERT INTO PurchaseOrder
                        (Supplier_Id, InvoiceNumber, PurchaseDate, TotalAmount, DiscountAmount)
                        VALUES (@SupplierId,@InvoiceNumber,GETDATE(),@Total,0);
                        SELECT SCOPE_IDENTITY();";
                        cmd.Parameters.AddWithValue("@SupplierId", SelectedSupplier.Supplier_Id);
                        cmd.Parameters.AddWithValue("@InvoiceNumber", BillNumber ?? "");
                        cmd.Parameters.AddWithValue("@Total", items.Sum(x => x.Total));
                        purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (var item in items)
                    {
                        using var cmd = con.CreateCommand();
                        cmd.Transaction = tran;
                        cmd.CommandText = @"
                        INSERT INTO PurchaseOrderDetails
                        (PurchaseOrder_Id, Product_Id, Quantity, PurchasePrice, LineDiscount)
                        VALUES (@PurchaseOrderId,@ProductId,@Qty,@Price,@LineDiscount)";
                        cmd.Parameters.AddWithValue("@PurchaseOrderId", purchaseId);
                        cmd.Parameters.AddWithValue("@ProductId", item.SelectedProduct.Product_Id);
                        cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmd.Parameters.AddWithValue("@Price", item.Price);
                        cmd.Parameters.AddWithValue("@LineDiscount", item.LineDiscount);
                        cmd.ExecuteNonQuery();
                    }
                    // ✅ 3️⃣ Update supplier total balance
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tran;
                        cmd.CommandText = @"
                        UPDATE Supplier
                        SET Total_Balance = ISNULL(Total_Balance,0) + @PurchaseTotal
                        WHERE Supplier_Id = @SupplierId";
                        cmd.Parameters.AddWithValue("@PurchaseTotal", items.Sum(x => x.Total));
                        cmd.Parameters.AddWithValue("@SupplierId", SelectedSupplier.Supplier_Id);

                        cmd.ExecuteNonQuery();
                    }


                    tran.Commit();
                    MessageBox.Show("Purchase saved successfully!");
                    Purchases.Clear();
                    Purchases.Add(new Purchase { IsInputRow = true });
                    SelectedSupplier = null;
                    BillNumber = "";
                    TotalAmount = 0;
                    TotalPurchases = 0;
                }
                catch (Exception ex) { tran.Rollback(); MessageBox.Show(ex.Message); }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
