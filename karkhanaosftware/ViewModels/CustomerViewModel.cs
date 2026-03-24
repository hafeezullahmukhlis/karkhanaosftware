using karkhanaosftware.Commands;
using karkhanaosftware.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace karkhanaosftware.ViewModels
{
    public class CustomerViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Customer> Customers { get; set; }
        public Customer customer { get; set; }
        public ICommand AddCustomerCommand { get; }
        private RelyCommands _addCustomerRelayCommand;

        public CustomerViewModel()
        {
            Customers = new ObservableCollection<Customer>();
            customer = new Customer();
            customer.PropertyChanged += Customer_PropertyChanged;
            _addCustomerRelayCommand = new RelyCommands(AddCustomer, CanAddCustomer);
            AddCustomerCommand = _addCustomerRelayCommand;
        }

        private bool CanAddCustomer(object obj)
        {
            return !string.IsNullOrWhiteSpace(customer.Customer_Name)
                && !string.IsNullOrWhiteSpace(customer.Contact)
                && !string.IsNullOrWhiteSpace(customer.Address)
                && customer.Balance >= 0;
        }

        private void AddCustomer(object obj)
        {
            try
            {
                using var con = DBConn.GetConnection();
                using var cmd = con.CreateCommand();

                cmd.CommandText = @"INSERT INTO Customer 
                (Customer_Name, Contact, Address, Balance) VALUES (@Customer_Name, @Contact, @Address, @Balance)";
                cmd.Parameters.AddWithValue("@Customer_Name", customer.Customer_Name);
                cmd.Parameters.AddWithValue("@Contact", customer.Contact);
                cmd.Parameters.AddWithValue("@Address", customer.Address);
                cmd.Parameters.AddWithValue("@Balance", customer.Balance);
                cmd.ExecuteNonQuery();
                Customers.Add(customer);
                customer = new Customer();
                //OnPropertyChanged(nameof(customer));

                MessageBox.Show("Customer Added Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Customer_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            _addCustomerRelayCommand.RaiseCanExecuteChanged();
        }
    }
}
