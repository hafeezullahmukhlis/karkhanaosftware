using karkhanaosftware.Commands;
using karkhanaosftware.Models;
using karkhanaosftware.Views;
using System.ComponentModel;
using System.Windows.Input;

namespace karkhanaosftware.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand ShowWindowCommand {get;}
        public ICommand ShowPurchaseWindowCommand { get;  }
        public ICommand ShowSupplierWindowCommand { get; }
        public ICommand ShowCustomerWindowCommand { get; }


        public MainViewModel()
        {
            ShowWindowCommand = new RelyCommands(ShowWindow, CanShowWindow);
            ShowPurchaseWindowCommand = new RelyCommands(ShowPurchaseWindow, CanPurchaseShowWindow);
            ShowSupplierWindowCommand = new RelyCommands(ShowsupplierWindow, CanShowWindow);
            ShowCustomerWindowCommand = new RelyCommands(ShowCustomerWindow, CanShowWindow);

        }

        private void ShowCustomerWindow(object obj)
        {
           CustomerManagement customerManagement = new CustomerManagement();
            customerManagement.Show();
        }

        private void ShowsupplierWindow(object obj)
        {
            Views.SupplierManagement supplierManagement = new Views.SupplierManagement();
            supplierManagement.Show();
        }

        private void ShowPurchaseWindow(object obj)
        {
           Views.Purchase purchase = new Views.Purchase();
            purchase.Show();
        }

        private bool CanPurchaseShowWindow(object obj)
        {
             return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void ShowWindow(object obj )
        {
          
            ProductManagement productManagement = new ProductManagement();
            productManagement.Show();
            
        }

        private bool CanShowWindow(object obj)
        {
            return true;
        }
    }
    
}
