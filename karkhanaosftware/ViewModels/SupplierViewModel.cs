using karkhanaosftware.Commands;
using karkhanaosftware.Models;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
namespace karkhanaosftware.ViewModels
{
    public class SupplierViewModel : INotifyPropertyChanged
    {
        public int TotalSuppliers
        {
            get => suppliers?.Count ?? 0;
        }

        public ObservableCollection<Supplier> suppliers { get; set; }
        public Supplier CurrentSupplier { get; set; }
        public ICommand AddSupplierCommand { get; }

        public SupplierViewModel()
        {
            suppliers = new ObservableCollection<Supplier>();
            CurrentSupplier = new Supplier();
            CurrentSupplier.PropertyChanged += CurrentSupplier_PropertyChanged;
            OnPropertyChanged(nameof(CurrentSupplier));
            AddSupplierCommand = new RelyCommands(AddSupplier, CanAddSupplier);
            suppliers.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(TotalSuppliers));
            };

            LoadSuppliers();

        }

        private bool CanAddSupplier(object obj)
        {
            return !string.IsNullOrWhiteSpace(CurrentSupplier.Supplier_Name)
            && CurrentSupplier.TotalBalance >= 0;
           
        }
        private void CurrentSupplier_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            (AddSupplierCommand as RelyCommands)?.RaiseCanExecuteChanged();
        }



        private void AddSupplier(object obj)
        {
            try
            {
                using var con = DBConn.GetConnection();
                using var cmd = con.CreateCommand();

                cmd.CommandText = @"INSERT INTO Supplier (Supplier_Name, Total_Balance) VALUES (@Supplier_Name, @Total_Balance)";
                cmd.Parameters.AddWithValue("@Supplier_Name", CurrentSupplier.Supplier_Name);
                cmd.Parameters.AddWithValue("@Total_Balance", CurrentSupplier.TotalBalance);
                cmd.ExecuteNonQuery();
                suppliers.Add(CurrentSupplier);
                MessageBox.Show("Supplier Added Successfully");
                CurrentSupplier = new Supplier();
                CurrentSupplier.PropertyChanged += CurrentSupplier_PropertyChanged;
                OnPropertyChanged(nameof(CurrentSupplier));

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
       => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void LoadSuppliers()
        {
            try
            {
                using SqlConnection con = DBConn.GetConnection();
                using SqlCommand cmd = con.CreateCommand();

                cmd.CommandText = "SELECT * FROM Supplier";

                using SqlDataReader reader = cmd.ExecuteReader();

                suppliers.Clear();

                while (reader.Read())
                {
                    suppliers.Add(new Supplier
                    {
                        Supplier_Id = reader.GetInt32(0),
                        Supplier_Name = reader.GetString(1)
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error");
            }
        }
    }
}
