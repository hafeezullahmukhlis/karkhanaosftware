using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karkhanaosftware.Models
{
   public class Supplier : INotifyPropertyChanged
    {
        public int Supplier_Id { get; set; }
        private string _supplierName;
        public string Supplier_Name
        {
            get => _supplierName;
            set
            {
                _supplierName = value;
                OnPropertyChanged(nameof(Supplier_Name));
            }
        }
        public string Recietp_Details { get; set; }
        public decimal Paid { get; set; }
        public decimal Recieved { get; set; }
        public decimal _totalBalance;
        public decimal TotalBalance
        {
            get => _totalBalance;
            set
            {
                _totalBalance = value;
                OnPropertyChanged(nameof(TotalBalance));

            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
