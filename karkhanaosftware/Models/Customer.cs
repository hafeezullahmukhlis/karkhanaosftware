using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karkhanaosftware.Models
{
    public class Customer : INotifyPropertyChanged
    {
        private int _Customer_Id;
        private string _Customer_Name;
        private string _address;
        private string _contact;
        private decimal _balance;

        public int Customer_Id
        {
          // First synattx   //  get { return _Customer_Id; }
          
          // Second synttax is below 
            get => _Customer_Id;
            set { _Customer_Id = value; OnPropertyChanged(nameof(Customer_Id));  }

        } 
        public string Customer_Name
        {
            get => _Customer_Name;
            set { _Customer_Name = value; OnPropertyChanged(nameof(Customer_Name)); }
        }
        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(nameof(Address));}
        }
        public string Contact
        {
            get => _contact;
            set { _contact = value; OnPropertyChanged(nameof(Contact));}
        }
        public decimal Balance
        {
            get => _balance;
            set { _balance = value; OnPropertyChanged(nameof(Balance)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
          => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
